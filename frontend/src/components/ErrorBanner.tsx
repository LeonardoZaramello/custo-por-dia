interface ErrorBannerProps {
  message: string;
  onRetry?: () => void;
}

export function ErrorBanner({ message, onRetry }: ErrorBannerProps) {
  return (
    <div className="alert" role="alert">
      <div className="alert-body">
        <strong>Não foi possível atualizar.</strong>
        <p>{message}</p>
      </div>

      {onRetry ? (
        <button className="alert-retry" type="button" onClick={onRetry}>
          Tentar novamente
        </button>
      ) : null}
    </div>
  );
}
