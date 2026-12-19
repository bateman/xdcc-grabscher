// Fake answers of /api/v1 for the mock server (made-up hosts, bots and files)
const servers = [
  { guid: 's1', name: 'irc.example-files.org', port: 6667, enabled: true, connected: true, channelCount: 6 },
  { guid: 's2', name: 'irc.example-net.it', port: 6667, enabled: true, connected: false, errorCode: 'ConnectionRefused', channelCount: 2 },
  { guid: 's3', name: 'irc.example-old.net', port: 6697, enabled: false, connected: false, channelCount: 0 },
];

export function fixtures(method, route, body) {
  if (method === 'GET' && route === '/system/status') {
    return { version: '3.3.3.2', startTime: '2026-12-19T18:49:45Z', uptimeSeconds: 93780, runtime: 'Mono 6.12.0.200' };
  }
  if (method === 'GET' && route === '/servers') return servers;
  const put = route.match(/^\/servers\/(\w+)$/);
  if (method === 'PUT' && put) {
    const server = servers.find((s) => s.guid === put[1]);
    if (server && typeof body?.enabled === 'boolean') server.enabled = body.enabled;
    return server;
  }
  return undefined;
}
