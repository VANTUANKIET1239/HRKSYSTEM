# HRK GitHub Actions

| Workflow | When it runs | Result |
| --- | --- | --- |
| [HRK CI](../.github/workflows/ci.yml) | PRs to `master`, pushes to `master` | Tests the seven .NET projects and the pinned Angular frontend. PRs build all seven backend Docker images without pushing. A successful `master` run publishes commit-tagged images to GHCR and attaches the exact image digests and frontend files to that run. |
| [HRK integration tests](../.github/workflows/integration.yml) | Called by CI on `master`, or manually | Runs the Docker-backed observability tests and Redis test on Linux, and the repository's opt-in LocalDB fixtures on Windows. These use disposable test data, not application databases. |
| [Deploy HRK](../.github/workflows/deploy.yml) | Manual, from `master` | Deploys the artifacts of a successful `master` CI run to `staging` or `production`. The same run ID promotes the same images and frontend. |

The deployment workflow does not run SQL scripts or change a database schema. The target's databases and broker topology must already be compatible with the release.

## Repository settings

- After the first successful PR run, make the **PR checks** job required on `master`. It checks the backend, frontend, and Docker jobs together.
- The root repo tracks the frontend at a pinned submodule commit. If the frontend repo is private, add the repository secret `HRK_UI_READ_TOKEN` with read access to both repositories. Fork PRs cannot receive that secret, so frontend-dependent checks need a trusted branch or another repository-approved way to access the pinned frontend. Never use `pull_request_target` to execute fork code with the token.
- The publish job uses the built-in GitHub token for GHCR. Give the publishing repository access if packages with the same names already exist. Keep image digests and release artifacts for as long as those releases need to be deployable; the workflow artifacts are retained for 90 days unless repository policy limits retention.
- CI pins the existing .NET 9 target; upgrade the SDK, target frameworks, and Docker runtime images together when moving to a supported .NET release.

## Configure a deployment target

Create `staging` and `production` GitHub environments. Restrict deployment branches to `master` and configure production review if your GitHub plan supports it. Set these values per environment:

| Kind | Name | Value |
| --- | --- | --- |
| Variable | `DEPLOY_HOST` | SSH hostname or IPv4 address, reachable by the runner on port 22 |
| Variable | `DEPLOY_USER` | Deployment account on that host |
| Variable | `DEPLOY_DIRECTORY` | Absolute directory for the target stack, for example `/srv/hrk/staging` |
| Variable | `DEPLOY_HEALTH_URL` | Readiness URL as seen **on that server**; defaults to `http://127.0.0.1:5000/health/ready` |
| Secret | `DEPLOY_SSH_KEY` | SSH private key for the deployment account |
| Secret | `DEPLOY_SSH_KNOWN_HOSTS` | Independently verified `known_hosts` entry for the deployment host |

On the Linux target, provision Docker Compose, `curl`, a server-side GHCR login with pull access to private packages, and a target-owned `compose.yaml` in `DEPLOY_DIRECTORY`. Adapt the service definitions from [base Compose](../docker-compose.yml) and the [observability overlay](../docker-compose.observability.yml); do not copy the development credentials or public port bindings into a deployed environment. Configure secrets and databases on the host. Start infrastructure dependencies before deployment; the release job only updates `apigateway`, `hrk.auth`, `hrk.game`, `hrk.realtime`, `hrk.language`, `hrk.admin`, and `hrk.activity`. Keep the same Compose project name between releases.

Serve the SPA from `DEPLOY_DIRECTORY/current/frontend` with an `index.html` fallback. Proxy `/gateway/` to Gateway and `/hubs/realtime` (including WebSocket upgrades) to Realtime, retaining those path prefixes. The CI frontend build uses these same-origin routes instead of the frontend repository's localhost defaults.

Dispatch **Deploy HRK** with the successful CI run ID. The workflow verifies the run, transfers the frontend and image digest manifest, pulls the images, and checks [Gateway readiness](./health-checks.md#endpoint-tại-từng-service) before promoting the frontend. If readiness fails, it restores the previous application image manifest when one is available. To roll back after a successful deployment, dispatch again with the earlier successful CI run ID. A first deployment has no previous release to restore, and a rollback never modifies a database.
