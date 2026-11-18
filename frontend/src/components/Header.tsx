import type { AuthUser } from '../api/types';

interface HeaderProps {
  theme: 'light' | 'dark';
  onToggleTheme: () => void;
  user?: AuthUser;
  onLogout?: () => void;
}

export function Header({ theme, onToggleTheme, user, onLogout }: HeaderProps) {
  const isDark = theme === 'dark';
  const firstName = user?.name.trim().split(/\s+/)[0] ?? '';

  return (
    <header className="topbar">
      <div className="brand" aria-label="Custo por Dia">
        <span className="brand-mark" aria-hidden="true">
          R$
        </span>
        <span>
          custo<span className="slash">/</span>dia
        </span>
      </div>

      <div className="topbar-actions">
        {user ? (
          <div className="user-area">
            <span className="user-name">Olá, {firstName}</span>
            {onLogout ? (
              <button className="logout-btn" type="button" onClick={onLogout}>
                Sair
              </button>
            ) : null}
          </div>
        ) : null}

        <button
          className="icon-btn"
          type="button"
          onClick={onToggleTheme}
          aria-label={isDark ? 'Ativar tema claro' : 'Ativar tema escuro'}
          aria-pressed={isDark}
        >
          {isDark ? (
            <svg
              width="18"
              height="18"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="1.8"
              strokeLinecap="round"
              strokeLinejoin="round"
              aria-hidden="true"
            >
              <circle cx="12" cy="12" r="4" />
              <path d="M12 2v2M12 20v2M4.93 4.93l1.41 1.41M17.66 17.66l1.41 1.41M2 12h2M20 12h2M4.93 19.07l1.41-1.41M17.66 6.34l1.41-1.41" />
            </svg>
          ) : (
            <svg
              width="18"
              height="18"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="1.8"
              strokeLinecap="round"
              strokeLinejoin="round"
              aria-hidden="true"
            >
              <path d="M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79Z" />
            </svg>
          )}
        </button>
      </div>
    </header>
  );
}
