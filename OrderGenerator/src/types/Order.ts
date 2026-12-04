export type Asset = "PETR4" | "VALE3" | "VIIA4";
export type Side = "C" | "V";

export interface OrderRequest {
  ativo: Asset;
  lado: Side;
  quantidade: number;
  preco: number;
}

export interface OrderResponse {
  sucesso: boolean;
  exposicao_atual: number | null;
  msg_erro: string | null;
}

export interface OrderFormValues {
  ativo: Asset;
  lado: "Compra" | "Venda";
  quantidade: string;
  preco: string;
}

export type ExposureByAsset = Record<Asset, number | null>;
