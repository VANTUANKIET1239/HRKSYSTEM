import { readFileSync, writeFileSync } from 'node:fs';

// The pinned UI's production preset uses localhost. Release artifacts use the
// same origin for both API and SignalR, so one build can be promoted unchanged.
const path = 'environments/prod/environment.prod.ts';
let config = readFileSync(path, 'utf8');

for (const [name, value] of Object.entries({ baseUrl: '/gateway/', realtimeUrl: '/hubs/realtime' })) {
  const property = new RegExp(`^(\\s*${name}:\\s*)['"][^'"\\r\\n]*['"]`, 'gm');
  if ([...config.matchAll(property)].length !== 1) {
    throw new Error(`Expected one ${name} string in ${path}; check the pinned frontend configuration.`);
  }
  config = config.replace(property, (_, prefix) => `${prefix}${JSON.stringify(value)}`);
}

writeFileSync(path, config);
