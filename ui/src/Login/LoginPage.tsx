import React, { FormEvent, useState } from 'react';
import { ApiError } from 'Api/client';
import { useLogin } from 'Api/hooks';
import Button from 'Components/Link/Button';
import { kinds } from 'Helpers/Props';
import styles from './LoginPage.module.css';

function LoginPage() {
  const [password, setPassword] = useState('');
  const login = useLogin();

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault();
    login.mutate(password);
  };

  const error = login.error as ApiError | null;

  return (
    <div className={styles.center}>
      <form className={styles.panel} onSubmit={handleSubmit}>
        <div className={styles.brand}>XDCCGetarr</div>

        <label className={styles.label} htmlFor="password">
          Password
        </label>
        <input
          id="password"
          className={styles.input}
          type="password"
          autoComplete="current-password"
          autoFocus={true}
          value={password}
          onChange={(event) => setPassword(event.target.value)}
        />

        {error ? (
          <div className={styles.error} role="alert">
            {error.status === 401 ? 'Wrong password' : error.message}
          </div>
        ) : null}

        <Button
          className={styles.submit}
          kind={kinds.PRIMARY}
          type="submit"
          isDisabled={login.isPending || !password}
        >
          Log in
        </Button>
      </form>
    </div>
  );
}

export default LoginPage;
