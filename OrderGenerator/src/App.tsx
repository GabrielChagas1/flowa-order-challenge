import { BarChart3 } from "lucide-react";
import { useEffect, useState } from "react";
import { ExposureCard } from "./components/ExposureCard";
import { OrderForm } from "./components/OrderForm";
import { OrderResult } from "./components/OrderResult";
import { getExposures, submitOrder } from "./services/orderService";
import type {
  Asset,
  ExposureByAsset,
  OrderRequest,
  OrderResponse,
} from "./types/Order";

const INITIAL_EXPOSURES: ExposureByAsset = {
  PETR4: null,
  VALE3: null,
  VIIA4: null,
};

function App() {
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [result, setResult] = useState<OrderResponse | null>(null);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [exposures, setExposures] =
    useState<ExposureByAsset>(INITIAL_EXPOSURES);
  const [lastUpdatedAsset, setLastUpdatedAsset] = useState<Asset | null>(null);

  useEffect(() => {
    let active = true;

    async function loadExposures() {
      try {
        const data = await getExposures();
        if (active) {
          setExposures(data);
        }
      } catch {
        // Mantém o estado inicial quando a API não estiver disponível.
      }
    }

    void loadExposures();

    return () => {
      active = false;
    };
  }, []);

  async function handleSubmit(order: OrderRequest) {
    setIsSubmitting(true);
    setErrorMessage(null);

    try {
      const response = await submitOrder(order);
      setResult(response);

      if (response.exposicao_atual !== null) {
        setExposures((current) => ({
          ...current,
          [order.ativo]: response.exposicao_atual,
        }));
        setLastUpdatedAsset(order.ativo);
      }
    } catch (error) {
      const message =
        error instanceof Error
          ? error.message
          : "Não foi possível enviar a ordem.";
      setErrorMessage(message);
      setResult(null);
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <div className="app">
      <header className="header">
        <div className="brand-group">
          <div className="brand-mark">
            <span className="brand-name">Flowa</span>
            {/* <span className="brand-tag">Trading</span> */}
          </div>
          <span className="brand-divider" aria-hidden="true" />
          <div className="brand-mark brand-mark-secondary">
            <span className="brand-name">Base Exchange</span>
            {/* <span className="brand-tag">Mercado</span> */}
          </div>
        </div>

        <div className="header-status">
          <span className="status-dot" aria-hidden="true" />
          <span>Ambiente de avaliação</span>
        </div>
      </header>

      <main className="main">
        <div className="page-intro">
          <p className="eyebrow">Painel de ordens</p>
          <h1>OrderGenerator</h1>
          <p className="subtitle">
            Registre ordens de compra e venda com controle de exposição
            financeira por ativo.
          </p>
        </div>

        <div className="content-grid">
          <section className="panel form-panel">
            <div className="panel-header">
              <div className="panel-title-row">
                <span className="panel-icon">
                  <BarChart3 size={18} />
                </span>
                <div>
                  <h2>Nova Ordem</h2>
                  <p className="panel-subtitle">
                    Preencha os dados para enviar a ordem ao OrderAccumulator.
                  </p>
                </div>
              </div>
            </div>

            <OrderForm isSubmitting={isSubmitting} onSubmit={handleSubmit} />
            <OrderResult result={result} errorMessage={errorMessage} />
          </section>

          <ExposureCard
            exposures={exposures}
            lastUpdatedAsset={lastUpdatedAsset}
          />
        </div>
      </main>

      <footer className="footer">
        <p>Flowa • Desafio técnico OrderGenerator / OrderAccumulator</p>
        <p className="footer-note">
          Dados de exposição exibidos apenas após resposta real da API.
        </p>
      </footer>
    </div>
  );
}

export default App;
