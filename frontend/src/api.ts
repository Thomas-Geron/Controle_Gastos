/**
 * Camada de acesso à API.
 *
 * Concentrar todas as chamadas HTTP em um único módulo é uma boa prática:
 * os componentes não conhecem URLs nem detalhes de fetch — apenas chamam
 * funções tipadas (ex.: api.criarPessoa(...)). Se a URL base ou o formato
 * de erro mudar, ajusta-se em um lugar só.
 */

import type {
  Pessoa,
  PessoaCreate,
  Totais,
  Transacao,
  TransacaoCreate,
} from './types';

/** URL base da API (backend .NET rodando localmente). */
const API_URL = 'http://localhost:5000/api';

/**
 * Extrai uma mensagem de erro legível da resposta da API.
 * O back-end retorna erros em dois formatos:
 *  1. Regras de negócio: { mensagem: "..." } (definido nos controllers);
 *  2. Validação automática do ASP.NET: { errors: { Campo: ["msg", ...] } }.
 */
async function extrairMensagemDeErro(response: Response): Promise<string> {
  try {
    const corpo = await response.json();

    if (corpo.mensagem) return corpo.mensagem;

    if (corpo.errors) {
      // Junta todas as mensagens de validação em um texto único
      return Object.values(corpo.errors as Record<string, string[]>)
        .flat()
        .join(' ');
    }
  } catch {
    // Corpo não era JSON — cai no fallback abaixo
  }
  return `Erro ${response.status} ao comunicar com o servidor.`;
}

/**
 * Wrapper genérico do fetch: monta a URL, trata erros e tipa o retorno.
 * O genérico <T> permite que cada chamada declare o tipo esperado.
 */
async function requisicao<T>(rota: string, options?: RequestInit): Promise<T> {
  let response: Response;

  try {
    response = await fetch(`${API_URL}${rota}`, {
      headers: { 'Content-Type': 'application/json' },
      ...options,
    });
  } catch {
    // fetch lança exceção quando o servidor está inacessível (rede/CORS)
    throw new Error(
      'Não foi possível conectar à API. Verifique se o back-end está rodando em http://localhost:5000.'
    );
  }

  if (!response.ok) {
    throw new Error(await extrairMensagemDeErro(response));
  }

  // DELETE retorna 204 No Content (sem corpo) — não há JSON para ler
  if (response.status === 204) return undefined as T;

  return response.json() as Promise<T>;
}

/** Funções da API, agrupadas por recurso. */
export const api = {
  // ----- Pessoas -----
  listarPessoas: () => requisicao<Pessoa[]>('/pessoas'),

  criarPessoa: (dados: PessoaCreate) =>
    requisicao<Pessoa>('/pessoas', {
      method: 'POST',
      body: JSON.stringify(dados),
    }),

  deletarPessoa: (id: number) =>
    requisicao<void>(`/pessoas/${id}`, { method: 'DELETE' }),

  // ----- Transações -----
  listarTransacoes: () => requisicao<Transacao[]>('/transacoes'),

  criarTransacao: (dados: TransacaoCreate) =>
    requisicao<Transacao>('/transacoes', {
      method: 'POST',
      body: JSON.stringify(dados),
    }),

  // ----- Totais -----
  consultarTotais: () => requisicao<Totais>('/totais'),
};

/** Formata um número como moeda brasileira (R$ 1.234,56). */
export function formatarMoeda(valor: number): string {
  return valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
}
