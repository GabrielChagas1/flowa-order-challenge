import type { ExposureByAsset, OrderRequest, OrderResponse } from "../types/Order";

const API_URL = import.meta.env.VITE_API_URL;

function getApiUrl(): string {
  if (!API_URL) {
    throw new Error("VITE_API_URL não foi configurada.");
  }

  return API_URL.replace(/\/$/, "");
}

export async function submitOrder(order: OrderRequest): Promise<OrderResponse> {
  let response: Response;

  try {
    response = await fetch(`${getApiUrl()}/api/orders`, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(order),
    });
  } catch {
    throw new Error(
      "Não foi possível conectar ao OrderAccumulator. Verifique se o backend está em execução.",
    );
  }

  let data: OrderResponse | null = null;

  try {
    data = (await response.json()) as OrderResponse;
  } catch {
    data = null;
  }

  if (!response.ok && response.status !== 400) {
    throw new Error(
      data?.msg_erro ?? "Erro inesperado ao enviar a ordem. Tente novamente.",
    );
  }

  if (!data) {
    throw new Error("A API retornou uma resposta inválida.");
  }

  return data;
}

export async function getExposures(): Promise<ExposureByAsset> {
  const response = await fetch(`${getApiUrl()}/api/orders/exposures`);

  if (!response.ok) {
    throw new Error("Não foi possível carregar as exposições.");
  }

  return (await response.json()) as ExposureByAsset;
}
