import type { FormConfig, FormSubmitResponse, LoginResponse } from './types';

const API_BASE = import.meta.env.VITE_API_URL ?? '';

function authHeaders(token: string): HeadersInit {
  return {
    'Content-Type': 'application/json',
    Authorization: `Bearer ${token}`
  };
}

export async function login(username: string, password: string): Promise<LoginResponse> {
  const res = await fetch(`${API_BASE}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password })
  });
  if (!res.ok) throw new Error('Invalid credentials');
  return res.json();
}

export async function fetchFormConfig(token: string, formName?: string): Promise<FormConfig> {
  const query = formName ? `?formName=${encodeURIComponent(formName)}` : '';
  const res = await fetch(`${API_BASE}/api/form-config${query}`, {
    headers: authHeaders(token)
  });
  if (!res.ok) throw new Error('Failed to load form configuration');
  return res.json();
}

export async function submitForm(
  token: string,
  formId: number,
  values: Record<string, string>
): Promise<FormSubmitResponse> {
  const res = await fetch(`${API_BASE}/api/form-submit`, {
    method: 'POST',
    headers: authHeaders(token),
    body: JSON.stringify({ formId, values })
  });
  const data: FormSubmitResponse = await res.json();
  if (!res.ok && !data.errors) throw new Error(data.message || 'Submit failed');
  return data;
}
