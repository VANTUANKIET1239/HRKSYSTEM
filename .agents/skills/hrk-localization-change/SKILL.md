---
name: hrk-localization-change
description: Add or change Vietnamese and English UI text, business messages, or translation bundles in HRK. Use for stable keys, parameterized messages, and the Language service publication or cache path.
---

# Change HRK localized text

Use the [localization guide](../../../docs/localization.md) to find the owning translation group, catalog files, and the publisher or loader relevant to the task. Do not change publication or cache code for a text-only edit.

1. Find how the text is rendered and whether its key already exists. Use the owning group (`common`, `auth`, `game`, or `hrm` as applicable) and update both `vi-VN` and `en-US`. Preserve stable keys and machine-readable error codes. If modifying source text changes a derived key, update its consumers and catalog together; do not change the shared hash algorithm.
2. On the backend, reuse the existing localization boundary. For dynamic business messages, use the existing key/template plus arguments or `BusinessException.Localized`; do not make handlers fetch translations. On the Angular frontend, use `HrkTranslatePipe` where rendered or the existing localized toast/template helper. Keep names and IDs as arguments, and match placeholder names so either language can reorder them.
3. For catalog changes, use the documented publication path for existing deployments. Seeding does not replace an already published bundle. For changes to publication itself, preserve immutable revisions, the current publication pointer, and the Outbox-backed Redis refresh; an older event must not downgrade the current revision.
4. Check the changed feature in both languages with representative parameters and its missing-key fallback. For backend or bundle changes, use the affected [Language tests](../../../Tests/Language.Tests). For catalog coverage or source checks, use the audit commands in the guide. Keep the existing bundle response contract and conditional request behavior if touching the loader or endpoint.
