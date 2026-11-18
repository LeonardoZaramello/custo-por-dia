import { useCallback, useEffect, useRef, useState } from 'react';
import { ApiError, calculate } from '../api/client';
import type { CalculationInputs, CalculationResult } from '../api/types';
import { useDebouncedValue } from './useDebouncedValue';

interface CalculationState {
  data: CalculationResult | null;
  loading: boolean;
  error: string | null;
}

export function useCalculation(inputs: CalculationInputs) {
  const debouncedInputs = useDebouncedValue(inputs, 300);
  const [state, setState] = useState<CalculationState>({
    data: null,
    loading: true,
    error: null,
  });
  const [attempt, setAttempt] = useState(0);
  const requestId = useRef(0);

  useEffect(() => {
    const controller = new AbortController();
    const currentRequest = ++requestId.current;

    setState((previous) => ({ ...previous, loading: true, error: null }));

    calculate(debouncedInputs, controller.signal)
      .then((data) => {
        if (currentRequest === requestId.current) {
          setState({ data, loading: false, error: null });
        }
      })
      .catch((error: unknown) => {
        if (controller.signal.aborted || currentRequest !== requestId.current)
          return;

        const message =
          error instanceof ApiError
            ? error.message
            : 'Não foi possível calcular agora.';

        setState((previous) => ({
          ...previous,
          loading: false,
          error: message,
        }));
      });

    return () => controller.abort();
  }, [debouncedInputs, attempt]);

  const retry = useCallback(() => setAttempt((value) => value + 1), []);

  return { ...state, retry };
}
