/**
 * Tela de consulta de totais (requisito do desafio):
 * lista todas as pessoas com total de receitas, despesas e saldo,
 * e ao final exibe o total geral consolidado.
 *
 * Todos os cálculos são feitos pelo BACK-END (TotaisController) — este
 * componente apenas exibe. Concentrar cálculos no servidor evita
 * divergências entre front e back e mantém uma única fonte da verdade.
 */

import { useEffect, useState } from 'react';
import { api, formatarMoeda } from '../api';
import type { Totais as TotaisDto } from '../types';

export function Totais() {
  const [totais, setTotais] = useState<TotaisDto | null>(null);
  const [erro, setErro] = useState('');
  const [carregando, setCarregando] = useState(true);

  useEffect(() => {
    api
      .consultarTotais()
      .then(setTotais)
      .catch((e: Error) => setErro(e.message))
      .finally(() => setCarregando(false));
  }, []);

  /** Classe CSS conforme o sinal do saldo (verde positivo, vermelho negativo). */
  function classeSaldo(valor: number): string {
    if (valor > 0) return 'receita';
    if (valor < 0) return 'despesa';
    return '';
  }

  if (carregando) return <p className="aviso">Carregando…</p>;
  if (erro) return <p className="erro">{erro}</p>;
  if (!totais || totais.pessoas.length === 0)
    return <p className="aviso">Nenhuma pessoa cadastrada para consultar totais.</p>;

  return (
    <section>
      <h2>Totais</h2>

      <table>
        <thead>
          <tr>
            <th>Pessoa</th>
            <th className="numero">Receitas</th>
            <th className="numero">Despesas</th>
            <th className="numero">Saldo</th>
          </tr>
        </thead>
        <tbody>
          {totais.pessoas.map((p) => (
            <tr key={p.pessoaId}>
              <td>{p.nome}</td>
              <td className="numero receita">{formatarMoeda(p.totalReceitas)}</td>
              <td className="numero despesa">{formatarMoeda(p.totalDespesas)}</td>
              <td className={`numero ${classeSaldo(p.saldo)}`}>
                {formatarMoeda(p.saldo)}
              </td>
            </tr>
          ))}
        </tbody>
        {/* Total geral ao final da listagem (requisito do desafio) */}
        <tfoot>
          <tr>
            <td>Total geral</td>
            <td className="numero receita">
              {formatarMoeda(totais.totalGeralReceitas)}
            </td>
            <td className="numero despesa">
              {formatarMoeda(totais.totalGeralDespesas)}
            </td>
            <td className={`numero ${classeSaldo(totais.saldoLiquidoGeral)}`}>
              {formatarMoeda(totais.saldoLiquidoGeral)}
            </td>
          </tr>
        </tfoot>
      </table>
    </section>
  );
}
