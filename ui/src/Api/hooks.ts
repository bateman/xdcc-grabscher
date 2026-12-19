import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { api } from './client';
import { Server, SystemStatus } from './types';

export function useAuth() {
  return useQuery({
    queryKey: ['auth'],
    queryFn: () => api<{ loggedIn: boolean }>('GET', '/auth'),
    staleTime: Infinity,
  });
}

export function useLogin() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (password: string) => api<void>('POST', '/login', { password }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['auth'] }),
  });
}

export function useLogout() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: () => api<void>('POST', '/logout'),
    onSuccess: () => {
      queryClient.setQueryData(['auth'], { loggedIn: false });
      queryClient.removeQueries({
        predicate: (query) => query.queryKey[0] !== 'auth',
      });
    },
  });
}

export function useSystemStatus() {
  return useQuery({
    queryKey: ['system', 'status'],
    queryFn: () => api<SystemStatus>('GET', '/system/status'),
  });
}

export function useServers() {
  return useQuery({
    queryKey: ['servers'],
    queryFn: () => api<Server[]>('GET', '/servers'),
  });
}

export function useSetServerEnabled() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ guid, enabled }: { guid: string; enabled: boolean }) =>
      api<Server>('PUT', `/servers/${guid}`, { enabled }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['servers'] }),
  });
}
