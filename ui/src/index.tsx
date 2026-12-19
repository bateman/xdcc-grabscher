import React from 'react';
import { createRoot } from 'react-dom/client';
import App from 'App/App';
import 'Styles/globals.css';
import './index.css';

createRoot(document.getElementById('root')!).render(<App />);
