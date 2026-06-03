import { useEffect, useState } from 'react';
import { fetchFormConfig, login, submitForm } from './api';
import { DynamicForm } from './components/DynamicForm';
import type { FormConfig, FormSubmitResponse } from './types';
import './App.css';

const TOKEN_KEY = 'dynamic_form_token';

export default function App() {
  const [token, setToken] = useState<string | null>(() => localStorage.getItem(TOKEN_KEY));
  const [config, setConfig] = useState<FormConfig | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [loginForm, setLoginForm] = useState({ username: 'demo', password: 'Demo@123' });
  const [serverErrors, setServerErrors] = useState<Record<string, string[]> | null>(null);

  useEffect(() => {
    if (!token) return;
    setLoading(true);
    setError(null);
    fetchFormConfig(token)
      .then(setConfig)
      .catch(() => {
        setError('Could not load form. Check API is running.');
        setToken(null);
        localStorage.removeItem(TOKEN_KEY);
      })
      .finally(() => setLoading(false));
  }, [token]);

  const handleLogin = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const res = await login(loginForm.username, loginForm.password);
      localStorage.setItem(TOKEN_KEY, res.token);
      setToken(res.token);
    } catch {
      setError('Invalid username or password.');
    } finally {
      setLoading(false);
    }
  };

  const handleLogout = () => {
    localStorage.removeItem(TOKEN_KEY);
    setToken(null);
    setConfig(null);
  };

  const handleSubmit = async (values: Record<string, string>) => {
    if (!token || !config) return;
    setServerErrors(null);
    const result: FormSubmitResponse = await submitForm(token, config.formId, values);
    if (!result.success && result.errors) {
      setServerErrors(result.errors);
      throw new Error(result.message);
    }
  };

  if (!token) {
    return (
      <div className="app">
        <header className="app-header">
          <span className="brand">Dynamic Form</span>
          <h1>Sign in</h1>
          <p className="subtitle">JWT authentication required for form APIs</p>
        </header>
        <main className="card login-card">
          <form onSubmit={handleLogin}>
            <div className="form-field">
              <label className="field-label" htmlFor="username">
                Username
              </label>
              <input
                id="username"
                className="field-input filled"
                value={loginForm.username}
                onChange={(e) => setLoginForm((p) => ({ ...p, username: e.target.value }))}
                autoComplete="username"
              />
            </div>
            <div className="form-field">
              <label className="field-label" htmlFor="password">
                Password
              </label>
              <input
                id="password"
                type="password"
                className="field-input filled"
                value={loginForm.password}
                onChange={(e) => setLoginForm((p) => ({ ...p, password: e.target.value }))}
                autoComplete="current-password"
              />
            </div>
            {error && <p className="form-error">{error}</p>}
            <button type="submit" className="submit-btn" disabled={loading}>
              {loading ? 'Signing in…' : 'Sign in'}
            </button>
          </form>
          <p className="hint">Demo: demo / Demo@123</p>
        </main>
      </div>
    );
  }

  return (
    <div className="app">
      <header className="app-header">
        <span className="brand">Dynamic Form</span>
        <h1>{config?.displayTitle ?? 'Claim Details'}</h1>
        <p className="subtitle">Rendered entirely from database configuration</p>
        <button type="button" className="logout-btn" onClick={handleLogout}>
          Sign out
        </button>
      </header>

      <main className="card">
        {loading && <p className="loading">Loading form…</p>}
        {error && <p className="form-error">{error}</p>}
        {serverErrors && (
          <div className="server-errors" role="alert">
            <strong>Server validation failed:</strong>
            <ul>
              {Object.entries(serverErrors).map(([key, msgs]) =>
                msgs.map((m, i) => (
                  <li key={`${key}-${i}`}>
                    {key}: {m}
                  </li>
                ))
              )}
            </ul>
          </div>
        )}
        {config && !loading && (
          <DynamicForm config={config} onSubmit={handleSubmit} />
        )}
      </main>
    </div>
  );
}
