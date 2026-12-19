// Based on Sonarr's Components/Error/ErrorBoundaryError.tsx (GPL-3.0-or-later),
// modified for XDCCGetarr on 2026-12-19: no stacktrace-js, no error image.
import React from 'react';
import translate from 'Utilities/String/translate';
import styles from './ErrorBoundaryError.module.css';

export interface ErrorBoundaryErrorProps {
  className: string;
  messageClassName: string;
  detailsClassName: string;
  message: string;
  error: Error;
  info: {
    componentStack: string;
  };
}

function ErrorBoundaryError(props: ErrorBoundaryErrorProps) {
  const {
    className = styles.container,
    messageClassName = styles.message,
    detailsClassName = styles.details,
    message = translate('ErrorLoadingContent'),
    error,
    info,
  } = props;

  return (
    <div className={className}>
      <div className={messageClassName}>{message}</div>

      <details className={detailsClassName}>
        {error ? <div>{error.message}</div> : null}
        <div>{info?.componentStack}</div>
      </details>
    </div>
  );
}

export default ErrorBoundaryError;
