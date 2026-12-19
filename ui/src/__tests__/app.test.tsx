import { QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import React from 'react';
import { MemoryRouter } from 'react-router-dom';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { AppRoutes, createQueryClient } from 'App/App';
import { formatUptime } from 'System/StatusPage';

function mockApi(routes: Record<string, unknown>) {
  vi.stubGlobal(
    'fetch',
    vi.fn(async (url: string) => {
      const path = url.replace('/api/v1', '');
      if (!(path in routes)) {
        return new Response(JSON.stringify({ message: 'not found' }), { status: 404 });
      }
      return new Response(JSON.stringify(routes[path]), { status: 200 });
    })
  );
}

function renderAt(path: string) {
  return render(
    <QueryClientProvider client={createQueryClient()}>
      <MemoryRouter initialEntries={[path]}>
        <AppRoutes />
      </MemoryRouter>
    </QueryClientProvider>
  );
}

afterEach(() => vi.unstubAllGlobals());

describe('AppRoutes', () => {
  it('shows the login page when not logged in', async () => {
    mockApi({ '/auth': { loggedIn: false } });
    renderAt('/system/status');
    expect(await screen.findByLabelText('Password')).toBeTruthy();
  });

  it('shows the status page when logged in', async () => {
    mockApi({
      '/auth': { loggedIn: true },
      '/system/status': {
        version: '3.3.3.2',
        startTime: '2026-12-19T18:00:00Z',
        uptimeSeconds: 93780,
      },
    });
    renderAt('/system/status');
    expect(await screen.findByText('3.3.3.2')).toBeTruthy();
    expect(screen.getByText('1d 2h 3m')).toBeTruthy();
    expect(screen.getByText('Networks')).toBeTruthy();
  });

  it('lists the servers on the networks page', async () => {
    mockApi({
      '/auth': { loggedIn: true },
      '/servers': [
        { guid: 'a', name: 'irc.example.org', port: 6667, enabled: true, connected: true, channelCount: 3 },
      ],
    });
    renderAt('/networks');
    expect(await screen.findByText('irc.example.org')).toBeTruthy();
    expect(screen.getByTitle('Connected')).toBeTruthy();
  });
});

describe('formatUptime', () => {
  it('formats hours and days', () => {
    expect(formatUptime(3660)).toBe('1h 1m');
    expect(formatUptime(86400)).toBe('1d 0h 0m');
  });
});

describe('serverStatus', () => {
  it('tells disabled, connected and failing servers apart', async () => {
    const { serverStatus } = await import('Network/NetworksPage');
    const server = { guid: 'a', name: 'x', port: 6667, channelCount: 0 };
    expect(serverStatus({ ...server, enabled: false, connected: false }).title).toBe('Disabled');
    expect(serverStatus({ ...server, enabled: true, connected: true }).title).toBe('Connected');
    expect(
      serverStatus({ ...server, enabled: true, connected: false, errorCode: 'ConnectionRefused' }).title
    ).toBe('Not connected: ConnectionRefused');
  });
});
