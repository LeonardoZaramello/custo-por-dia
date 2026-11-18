import { useState, type FormEvent } from 'react';
import { ApiError } from '../api/client';
import { useAuth } from '../auth';
import { Header } from './Header';

interface AuthPageProps {
  theme: 'light' | 'dark';
  onToggleTheme: () => void;
}

type Mode = 'login' | 'register';

export function AuthPage({ theme, onToggleTheme }: AuthPageProps) {
  const { login, register } = useAuth();
  const [mode, setMode] = useState<Mode>('login');
  const [name, setName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [submitting, setSubmitting] = useState(false);

  const switchMode = (nextMode: Mode) => {
    setMode(nextMode);
    setError(null);
    setPassword('');
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setError(null);

    const cleanName = name.trim();
    const cleanEmail = email.trim();

    if (mode === 'register' && cleanName.length < 2) {
      setError('Informe seu nome completo.');
      return;
    }

    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(cleanEmail)) {
      setError('Informe um e-mail válido.');
      return;
    }

    if (mode === 'register' && password.length < 8) {
      setError('A senha precisa ter pelo menos 8 caracteres.');
      return;
    }

    if (mode === 'login' && password.length === 0) {
      setError('Informe sua senha.');
      return;
    }

    setSubmitting(true);

    try {
      if (mode === 'login') {
        await login({ email: cleanEmail, password });
      } else {
        await register({ name: cleanName, email: cleanEmail, password });
      }
    } catch (err) {
      setError(
        err instanceof ApiError
          ? err.message
          : 'Não foi possível concluir a autenticação. Tente novamente.'
      );
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="wrap auth-wrap">
      <Header theme={theme} onToggleTheme={onToggleTheme} />

      <main className="auth-main">
        <section className="card auth-card" aria-labelledby="auth-title">
          <p className="auth-kicker">Sua conta</p>
          <h1 id="auth-title">
            {mode === 'login' ? 'Entrar' : 'Criar conta'}
          </h1>
          <p className="auth-sub">
            {mode === 'login'
              ? 'Acesse seu histórico de simulações e continue de onde parou.'
              : 'Crie sua conta para salvar simulações e acessar seus números em qualquer sessão.'}
          </p>

          <div className="auth-tabs" role="group" aria-label="Entrar ou criar conta">
            <button
              type="button"
              aria-pressed={mode === 'login'}
              onClick={() => switchMode('login')}
            >
              Entrar
            </button>
            <button
              type="button"
              aria-pressed={mode === 'register'}
              onClick={() => switchMode('register')}
            >
              Criar conta
            </button>
          </div>

          <form className="auth-form" onSubmit={handleSubmit} noValidate>
            {mode === 'register' ? (
              <div className="field">
                <label htmlFor="auth-name">Nome</label>
                <input
                  className="input auth-input"
                  id="auth-name"
                  name="name"
                  type="text"
                  autoComplete="name"
                  placeholder="Seu nome"
                  value={name}
                  onChange={(event) => setName(event.target.value)}
                  minLength={2}
                  maxLength={120}
                />
              </div>
            ) : null}

            <div className="field">
              <label htmlFor="auth-email">E-mail</label>
              <input
                className="input auth-input"
                id="auth-email"
                name="email"
                type="email"
                autoComplete="email"
                placeholder="voce@exemplo.com"
                value={email}
                onChange={(event) => setEmail(event.target.value)}
                maxLength={255}
              />
            </div>

            <div className="field">
              <label htmlFor="auth-password">Senha</label>
              <input
                className="input auth-input"
                id="auth-password"
                name="password"
                type="password"
                autoComplete={mode === 'login' ? 'current-password' : 'new-password'}
                placeholder={mode === 'login' ? 'Sua senha' : 'Mínimo de 8 caracteres'}
                value={password}
                onChange={(event) => setPassword(event.target.value)}
                minLength={mode === 'register' ? 8 : undefined}
                maxLength={128}
              />
              {mode === 'register' ? (
                <p className="auth-hint">Use pelo menos 8 caracteres.</p>
              ) : null}
            </div>

            {error ? (
              <div className="auth-error" role="alert">
                {error}
              </div>
            ) : null}

            <button className="auth-submit" type="submit" disabled={submitting}>
              {submitting
                ? 'Aguarde…'
                : mode === 'login'
                  ? 'Entrar'
                  : 'Criar minha conta'}
            </button>
          </form>

          <p className="auth-switch">
            {mode === 'login' ? 'Ainda não tem conta?' : 'Já tem uma conta?'}{' '}
            <button
              type="button"
              onClick={() => switchMode(mode === 'login' ? 'register' : 'login')}
            >
              {mode === 'login' ? 'Criar conta' : 'Entrar'}
            </button>
          </p>

          <p className="auth-note">
            A senha é armazenada com hash e a sessão usa um token JWT.
          </p>
        </section>
      </main>
    </div>
  );
}
