import { AlertCircle, CheckCircle2 } from "lucide-react";
import type { OrderResponse } from "../types/Order";

interface OrderResultProps {
  result: OrderResponse | null;
  errorMessage: string | null;
}

function formatCurrency(value: number): string {
  return value.toLocaleString("pt-BR", {
    style: "currency",
    currency: "BRL",
  });
}

export function OrderResult({ result, errorMessage }: OrderResultProps) {
  if (errorMessage) {
    return (
      <div className="feedback feedback-error" role="alert">
        <div className="feedback-icon">
          <AlertCircle size={20} />
        </div>
        <div>
          <strong>Erro de comunicação</strong>
          <p>{errorMessage}</p>
        </div>
      </div>
    );
  }

  if (!result) {
    return null;
  }

  const isSuccess = result.sucesso;

  return (
    <div
      className={`feedback ${isSuccess ? "feedback-success" : "feedback-error"}`}
      role="status"
      aria-live="polite"
    >
      <div className="feedback-icon">
        {isSuccess ? <CheckCircle2 size={20} /> : <AlertCircle size={20} />}
      </div>
      <div>
        <strong>{isSuccess ? "Ordem aceita" : "Ordem rejeitada"}</strong>
        <p>
          Exposição atual:{" "}
          <span className="feedback-value">
            {result.exposicao_atual !== null
              ? formatCurrency(result.exposicao_atual)
              : "não disponível"}
          </span>
        </p>
        {result.msg_erro && <p className="feedback-message">{result.msg_erro}</p>}
      </div>
    </div>
  );
}
