/**
 * Tela de cadastro de transações.
 * Funcionalidades (conforme o desafio): criação e listagem.
 *
 * Regra de negócio refletida na interface: ao selecionar uma pessoa
 * menor de 18 anos, a opção "Receita" é desabilitada e um aviso é exibido.
 * A validação REAL acontece no back-end (TransacoesController) — a UI
 * apenas evita que o usuário cometa o erro, melhorando a experiência.
 */

import { FormEvent, useEffect, useState } from 'react';
import { api, formatarMoeda } from '../api';
import type { Pessoa, TipoTransacao, Transacao } from '../types';

export function Transacoes() {
  // ----- Dados vindos da API -----
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [pessoas, setPessoas] = useState<Pessoa[]>([]); // Para o select do formulário

  // ----- Campos do formulário -----
  const [descricao, setDescricao] = useState('');
  const [valor, setValor] = useState('');
  const [tipo, setTipo] = useState<TipoTransacao>('Despesa');
  const [pessoaId, setPessoaId] = useState('');

  const [erro, setErro] = useState('');
  const [carregando, setCarregando] = useState(true);

  /** Busca transações e pessoas em paralelo (Promise.all evita duas esperas em série). */
  async function carregarDados() {
    try {
      const [listaTransacoes, listaPessoas] = await Promise.all([
        api.listarTransacoes(),
        api.listarPessoas(),
      ]);
      setTransacoes(listaTransacoes);
      setPessoas(listaPessoas);
      setErro('');
    } catch (e) {
      setErro((e as Error).message);
    } finally {
      setCarregando(false);
    }
  }

  useEffect(() => {
    carregarDados();
  }, []);

  // Pessoa selecionada no formulário (ou undefined se nada selecionado).
  // Usada para aplicar a regra do menor de idade na interface.
  const pessoaSelecionada = pessoas.find((p) => p.id === Number(pessoaId));
  const selecionadaEhMenor = pessoaSelecionada !== undefined && pessoaSelecionada.idade < 18;

  /**
   * Se o usuário escolhe uma pessoa menor enquanto "Receita" está marcada,
   * o tipo volta automaticamente para "Despesa" (única opção válida).
   */
  function handleSelecionarPessoa(novoId: string) {
    setPessoaId(novoId);
    const pessoa = pessoas.find((p) => p.id === Number(novoId));
    if (pessoa && pessoa.idade < 18) {
      setTipo('Despesa');
    }
  }

  /** Envia o formulário de criação. */
  async function handleCriar(evento: FormEvent) {
    evento.preventDefault();

    try {
      await api.criarTransacao({
        descricao: descricao.trim(),
        valor: Number(valor),
        tipo,
        pessoaId: Number(pessoaId),
      });
      // Limpa apenas descrição e valor: manter a pessoa selecionada
      // facilita cadastrar várias transações seguidas da mesma pessoa.
      setDescricao('');
      setValor('');
      await carregarDados();
    } catch (e) {
      // Erros de regra de negócio do back-end (ex.: menor de idade
      // tentando receita via API) aparecem aqui.
      setErro((e as Error).message);
    }
  }

  return (
    <section>
      <h2>Transações</h2>

      {pessoas.length === 0 && !carregando ? (
        <p className="aviso">
          Cadastre pelo menos uma pessoa na aba "Pessoas" antes de criar transações.
        </p>
      ) : (
        <form className="formulario" onSubmit={handleCriar}>
          <label>
            Pessoa
            <select
              value={pessoaId}
              onChange={(e) => handleSelecionarPessoa(e.target.value)}
              required
            >
              <option value="" disabled>
                Selecione…
              </option>
              {pessoas.map((p) => (
                <option key={p.id} value={p.id}>
                  {p.nome} ({p.idade} anos)
                </option>
              ))}
            </select>
          </label>

          <label>
            Descrição
            <input
              type="text"
              value={descricao}
              onChange={(e) => setDescricao(e.target.value)}
              placeholder="Ex.: Supermercado"
              required
              maxLength={200}
            />
          </label>

          <label>
            Valor (R$)
            <input
              type="number"
              value={valor}
              onChange={(e) => setValor(e.target.value)}
              placeholder="Ex.: 150.00"
              required
              min={0.01}
              step={0.01}
            />
          </label>

          <label>
            Tipo
            <select
              value={tipo}
              onChange={(e) => setTipo(e.target.value as TipoTransacao)}
            >
              <option value="Despesa">Despesa</option>
              {/* Receita indisponível para menores de idade (regra do desafio) */}
              <option value="Receita" disabled={selecionadaEhMenor}>
                Receita
              </option>
            </select>
          </label>

          <button type="submit">Adicionar transação</button>
        </form>
      )}

      {/* Aviso da regra de negócio quando a pessoa selecionada é menor */}
      {selecionadaEhMenor && (
        <p className="aviso">
          {pessoaSelecionada!.nome} é menor de idade: apenas despesas podem ser
          cadastradas.
        </p>
      )}

      {erro && <p className="erro">{erro}</p>}

      {/* Listagem */}
      {carregando ? (
        <p className="aviso">Carregando…</p>
      ) : transacoes.length === 0 ? (
        <p className="aviso">Nenhuma transação cadastrada.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>Id</th>
              <th>Descrição</th>
              <th>Pessoa</th>
              <th>Tipo</th>
              <th className="numero">Valor</th>
            </tr>
          </thead>
          <tbody>
            {transacoes.map((t) => (
              <tr key={t.id}>
                <td>{t.id}</td>
                <td>{t.descricao}</td>
                <td>{t.pessoaNome}</td>
                <td>
                  <span className={t.tipo === 'Receita' ? 'receita' : 'despesa'}>
                    {t.tipo}
                  </span>
                </td>
                <td className="numero">{formatarMoeda(t.valor)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  );
}
