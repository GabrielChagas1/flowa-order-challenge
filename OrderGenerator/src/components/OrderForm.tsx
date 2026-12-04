import { ArrowDownCircle, ArrowUpCircle, LoaderCircle, Send } from "lucide-react";
import { useState } from "react";
import type { ChangeEvent, FormEvent } from "react";
import type { OrderFormValues, OrderRequest } from "../types/Order";

interface OrderFormProps {
  isSubmitting: boolean;
  onSubmit: (order: OrderRequest) => Promise<void>;
}

type FormErrors = Partial<Record<keyof OrderFormValues, string>>;

const INITIAL_VALUES: OrderFormValues = {
  ativo: "PETR4",
  lado: "Compra",
  quantidade: "",
  preco: "",
};

function parsePreco(value: string): number {
  const normalized = value.trim().replace(/\s/g, "").replace(",", ".");
  return Number(normalized);
}

function isMultipleOfCent(value: number): boolean {
  const cents = Math.round(value * 100);
  return Math.abs(value * 100 - cents) < 0.000000001;
}

function validate(values: OrderFormValues): FormErrors {
  const errors: FormErrors = {};

  if (!values.ativo) {
    errors.ativo = "Selecione um ativo.";
  }

  if (!values.lado) {
    errors.lado = "Selecione o lado.";
  }

  if (!values.quantidade.trim()) {
    errors.quantidade = "Informe a quantidade.";
  } else if (!/^\d+$/.test(values.quantidade.trim())) {
    errors.quantidade = "A quantidade deve ser um número inteiro.";
  } else {
    const quantidade = Number(values.quantidade);
    if (quantidade <= 0 || quantidade >= 100000) {
      errors.quantidade = "A quantidade deve ser maior que 0 e menor que 100.000.";
    }
  }

  if (!values.preco.trim()) {
    errors.preco = "Informe o preço.";
  } else {
    const preco = parsePreco(values.preco);
    if (!Number.isFinite(preco)) {
      errors.preco = "Informe um preço válido.";
    } else if (preco <= 0 || preco >= 1000) {
      errors.preco = "O preço deve ser maior que 0 e menor que 1.000.";
    } else if (!isMultipleOfCent(preco)) {
      errors.preco = "O preço deve ter no máximo duas casas decimais.";
    }
  }

  return errors;
}

function toOrderRequest(values: OrderFormValues): OrderRequest {
  return {
    ativo: values.ativo,
    lado: values.lado === "Compra" ? "C" : "V",
    quantidade: Number(values.quantidade),
    preco: Number(parsePreco(values.preco).toFixed(2)),
  };
}

export function OrderForm({ isSubmitting, onSubmit }: OrderFormProps) {
  const [values, setValues] = useState<OrderFormValues>(INITIAL_VALUES);
  const [errors, setErrors] = useState<FormErrors>({});

  function handleChange(
    event: ChangeEvent<HTMLInputElement | HTMLSelectElement>,
  ) {
    const { name, value } = event.target;
    const field = name as keyof OrderFormValues;

    setValues((current) => ({
      ...current,
      [field]: value,
    }) as OrderFormValues);

    setErrors((current) => ({
      ...current,
      [field]: undefined,
    }));
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (isSubmitting) {
      return;
    }

    const nextErrors = validate(values);
    setErrors(nextErrors);

    if (Object.keys(nextErrors).length > 0) {
      return;
    }

    await onSubmit(toOrderRequest(values));
  }

  return (
    <form className="order-form" onSubmit={handleSubmit} noValidate>
      <div className="field">
        <label htmlFor="ativo">Ativo</label>
        <select
          id="ativo"
          name="ativo"
          value={values.ativo}
          onChange={handleChange}
          disabled={isSubmitting}
        >
          <option value="PETR4">PETR4</option>
          <option value="VALE3">VALE3</option>
          <option value="VIIA4">VIIA4</option>
        </select>
        {errors.ativo && <p className="field-error">{errors.ativo}</p>}
      </div>

      <div className="field">
        <span className="field-label">Lado</span>
        <div className="side-options">
          <label className={`side-option ${values.lado === "Compra" ? "side-option-buy" : ""}`}>
            <input
              type="radio"
              name="lado"
              value="Compra"
              checked={values.lado === "Compra"}
              onChange={handleChange}
              disabled={isSubmitting}
            />
            <ArrowUpCircle size={18} />
            <span>Compra</span>
          </label>

          <label className={`side-option ${values.lado === "Venda" ? "side-option-sell" : ""}`}>
            <input
              type="radio"
              name="lado"
              value="Venda"
              checked={values.lado === "Venda"}
              onChange={handleChange}
              disabled={isSubmitting}
            />
            <ArrowDownCircle size={18} />
            <span>Venda</span>
          </label>
        </div>
        {errors.lado && <p className="field-error">{errors.lado}</p>}
      </div>

      <div className="field-row">
        <div className="field">
          <label htmlFor="quantidade">Quantidade</label>
          <input
            id="quantidade"
            name="quantidade"
            type="text"
            inputMode="numeric"
            placeholder="Ex.: 100"
            value={values.quantidade}
            onChange={handleChange}
            disabled={isSubmitting}
          />
          {errors.quantidade && <p className="field-error">{errors.quantidade}</p>}
        </div>

        <div className="field">
          <label htmlFor="preco">Preço (R$)</label>
          <input
            id="preco"
            name="preco"
            type="text"
            inputMode="decimal"
            placeholder="Ex.: 54,87"
            value={values.preco}
            onChange={handleChange}
            disabled={isSubmitting}
          />
          {errors.preco && <p className="field-error">{errors.preco}</p>}
        </div>
      </div>

      <button type="submit" className="submit-button" disabled={isSubmitting}>
        {isSubmitting ? <LoaderCircle size={18} className="spin" /> : <Send size={18} />}
        <span>{isSubmitting ? "Enviando ordem..." : "Enviar ordem"}</span>
      </button>
    </form>
  );
}
