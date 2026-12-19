import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import React from 'react';
import { BrowserRouter, Route, Routes } from 'react-router-dom';
import { ApiError } from 'Api/client';
import { useAuth } from 'Api/hooks';
import LoadingIndicator from 'Components/Loading/LoadingIndicator';
import Page from 'Components/Page/Page';
import PlaceholderPage from 'Components/Page/PlaceholderPage';
import LoginPage from 'Login/LoginPage';
import NetworksPage from 'Network/NetworksPage';
import StatusPage from 'System/StatusPage';

// The UI is served under /v2/ until it replaces the old one (vite.config.ts)
export const BASENAME = import.meta.env.BASE_URL.replace(/\/$/, '');

export function createQueryClient() {
  const queryClient: QueryClient = new QueryClient({
    defaultOptions: {
      queries: {
        retry: (count, error) =>
          !(error instanceof ApiError && error.status < 500) && count < 2,
        refetchOnWindowFocus: false,
      },
    },
  });

  // A 401 anywhere means the cookie expired: back to the login page
  queryClient.getQueryCache().subscribe((event) => {
    const error = event.query.state.error;

    if (error instanceof ApiError && error.status === 401 && event.query.queryKey[0] !== 'auth') {
      queryClient.setQueryData(['auth'], { loggedIn: false });
    }
  });

  return queryClient;
}

export function AppRoutes() {
  const { data, isLoading } = useAuth();

  if (isLoading) {
    return <LoadingIndicator />;
  }

  if (!data?.loggedIn) {
    return <LoginPage />;
  }

  return (
    <Page>
      <Routes>
        <Route path="/" element={<PlaceholderPage title="Search" />} />
        <Route path="/networks" element={<NetworksPage />} />
        <Route path="/activity/queue" element={<PlaceholderPage title="Queue" />} />
        <Route path="/activity/history" element={<PlaceholderPage title="History" />} />
        <Route path="/settings/*" element={<PlaceholderPage title="Settings" />} />
        <Route path="/system/status" element={<StatusPage />} />
        <Route path="/system/events" element={<PlaceholderPage title="Events" />} />
        <Route path="*" element={<PlaceholderPage title="This page" />} />
      </Routes>
    </Page>
  );
}

function App() {
  const [queryClient] = React.useState(createQueryClient);

  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter basename={BASENAME}>
        <AppRoutes />
      </BrowserRouter>
    </QueryClientProvider>
  );
}

export default App;
