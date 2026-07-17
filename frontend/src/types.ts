/**
 * Tipos compartilhados da aplicação.
 *
 * Cada interface aqui espelha um DTO do back-end (pasta Backend/DTOs).
 * Manter esse espelhamento é o que dá segurança de tipos de ponta a ponta:
 * se a API mudar, os erros aparecem em tempo de compilação no front.
 *
 * Observação: o ASP.NET serializa JSON em camelCase por padrão
 * (Nome -> nome, TotalReceitas -> totalReceitas), por isso as
 * propriedades aqui estão em camelCase.
 */

/** Tipo da transação — mesmos valores do enum TipoTransacao do C#. */
export type TipoTransacao = 'Despesa' | 'Receita';

/** Pessoa retornada pela API (PessoaResponseDto). */
export interface Pessoa {
  id: number;
  nome: string;
  idade: number;
}

/** Dados para criar uma pessoa (PessoaCreateDto). */
export interface PessoaCreate {
  nome: string;
  idade: number;
}

/** Transação retornada pela API (TransacaoResponseDto). */
export interface Transacao {
  id: number;
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: number;
  pessoaNome: string;
}

/** Dados para criar uma transação (TransacaoCreateDto). */
export interface TransacaoCreate {
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: number;
}

/** Totais de uma pessoa (TotalPessoaDto). */
export interface TotalPessoa {
  pessoaId: number;
  nome: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

/** Resposta da consulta de totais (TotaisResponseDto). */
export interface Totais {
  pessoas: TotalPessoa[];
  totalGeralReceitas: number;
  totalGeralDespesas: number;
  saldoLiquidoGeral: number;
}
