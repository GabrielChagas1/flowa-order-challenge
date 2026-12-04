import { TrendingUp } from "lucide-react";
import type { Asset, ExposureByAsset } from "../types/Order";

interface ExposureCardProps {
  exposures: ExposureByAsset;
  lastUpdatedAsset: Asset | null;
}

const ASSETS: Asset[] = ["PETR4", "VALE3", "VIIA4"];
const LIMIT = 1_000_000;

function formatCurrency(value: number): string {
  return value.toLocaleString("pt-BR", {
    style: "currency",
    currency: "BRL",
  });
}

function formatExposure(value: number | null): string {
  if (value === null) {
    return "—";
  }

  return formatCurrency(value);
}

function getLimitUsage(value: number): { percent: number; level: "low" | "medium" | "high" } {
  const percent = Math.min((Math.abs(value) / LIMIT) * 100, 100);

  if (percent >= 90) {
    return { percent, level: "high" };
  }

  if (percent >= 70) {
    return { percent, level: "medium" };
  }

  return { percent, level: "low" };
}

function formatPercent(value: number): string {
  return `${value.toLocaleString("pt-BR", {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  })}%`;
}

export function ExposureCard({ exposures, lastUpdatedAsset }: ExposureCardProps) {
  return (
    <section className="panel exposure-panel">
      <div className="panel-header">
        <div className="panel-title-row">
          <span className="panel-icon panel-icon-soft">
            <TrendingUp size={18} />
          </span>
          <div>
            <h2>Exposição por Ativo</h2>
            <p className="panel-subtitle">
              Atualizada com base nas respostas reais da API.
            </p>
          </div>
        </div>
      </div>

      <div className="exposure-list">
        {ASSETS.map((asset) => {
          const value = exposures[asset];
          const isUpdated = lastUpdatedAsset === asset;
          const usage = value === null ? null : getLimitUsage(value);

          return (
            <div
              key={asset}
              className={`exposure-item ${isUpdated ? "exposure-item-updated" : ""}`}
            >
              <div className="exposure-main">
                <div className="exposure-top">
                  <div>
                    <p className="exposure-asset">{asset}</p>
                    <p className="exposure-label">
                      {value === null ? "Aguardando operação" : "Exposição atual"}
                    </p>
                  </div>
                  <p
                    className={`exposure-value ${
                      value !== null && value < 0 ? "exposure-value-negative" : ""
                    }`}
                  >
                    {formatExposure(value)}
                  </p>
                </div>

                <div className="exposure-limit-row">
                  <span className="exposure-limit-label">Uso do limite</span>
                  <span className={`exposure-percent ${usage ? `exposure-percent-${usage.level}` : ""}`}>
                    {usage ? formatPercent(usage.percent) : "—"}
                  </span>
                </div>

                <div
                  className="limit-bar"
                  aria-label={`Uso do limite ${asset}`}
                  role="meter"
                  aria-valuemin={0}
                  aria-valuemax={100}
                  aria-valuenow={usage ? Number(usage.percent.toFixed(2)) : 0}
                >
                  <div
                    className={`limit-bar-fill ${usage ? `limit-bar-fill-${usage.level}` : ""}`}
                    style={{ width: `${usage?.percent ?? 0}%` }}
                  />
                </div>
              </div>
            </div>
          );
        })}
      </div>

      <p className="exposure-note">
        Limite absoluto por ativo: <strong>R$ 1.000.000,00</strong>
      </p>
    </section>
  );
}
