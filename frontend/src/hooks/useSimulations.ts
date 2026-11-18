import { useCallback, useEffect, useState } from 'react';
import { ApiError, deleteSimulation, listSimulations } from '../api/client';
import type { Simulation } from '../api/types';

export function useSimulations() {
  const [items, setItems] = useState<Simulation[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const refresh = useCallback(async () => {
    setLoading(true);
    setError(null);

    try {
      const data = await listSimulations();
      setItems(data);
    } catch (err) {
      setError(
        err instanceof ApiError
          ? err.message
          : 'Não foi possível carregar o histórico.',
      );
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void refresh();
  }, [refresh]);

  const remove = useCallback(async (id: string) => {
    await deleteSimulation(id);
    setItems((previous) => previous.filter((item) => item.id !== id));
  }, []);

  return { items, loading, error, refresh, remove };
}
