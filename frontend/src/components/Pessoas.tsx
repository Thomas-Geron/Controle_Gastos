/**
 * Tela de cadastro de pessoas.
 * Funcionalidades (conforme o desafio): criação, listagem e deleção.
 */

import { FormEvent, useEffect, useState } from 'react';
import { api } from '../api';
import type { Pessoa } from '../types';

export function Pessoas() {
  // ----- Estado do componente -----
  const [pessoas, setPessoas] = useState<Pessoa[]>([]); // Lista vinda da API
  const [nome, setNome] = useState('');                 // Campo do formulário
  const [idade, setIdade] = useState('');               // String p/ permitir campo vazio
  const [erro, setErro] = useState('');                 // Mensagem de erro exibida
  const [carregando, setCarregando] = useState(true);

  /** Busca a lista de pessoas na API. */
  async function carregarPessoas() {
    try {
      setPessoas(await api.listarPessoas());
      setErro('');
    } catch (e) {
      setErro((e as Error).message);
    } finally {
      setCarregando(false);
    }
  }

  // useEffect com [] roda uma vez, quando o componente monta:
  // é o momento de buscar os dados iniciais.
  useEffect(() => {
    carregarPessoas();
  }, []);

  /** Envia o formulário de criação. */
  async function handleCriar(evento: FormEvent) {
    evento.preventDefault(); // Impede o recarregamento da página

    try {
      await api.criarPessoa({ nome: nome.trim(), idade: Number(idade) });
      // Limpa o formulário e recarrega a lista para exibir o novo registro
      setNome('');
      setIdade('');
      await carregarPessoas();
    } catch (e) {
      setErro((e as Error).message);
    }
  }

  /** Deleta uma pessoa (com confirmação, pois a ação apaga as transações dela). */
  async function handleDeletar(pessoa: Pessoa) {
    const confirmou = window.confirm(
      `Excluir ${pessoa.nome}? Todas as transações dessa pessoa também serão apagadas.`
    );
    if (!confirmou) return;

    try {
      await api.deletarPessoa(pessoa.id);
      await carregarPessoas();
    } catch (e) {
      setErro((e as Error).message);
    }
  }

  return (
    <section>
      <h2>Pessoas</h2>

      {/* Formulário de criação */}
      <form className="formulario" onSubmit={handleCriar}>
        <label>
          Nome
          <input
            type="text"
            value={nome}
            onChange={(e) => setNome(e.target.value)}
            placeholder="Ex.: Maria Silva"
            required
            maxLength={100}
          />
        </label>

        <label>
          Idade
          <input
            type="number"
            value={idade}
            onChange={(e) => setIdade(e.target.value)}
            placeholder="Ex.: 30"
            required
            min={0}
            max={130}
          />
        </label>

        <button type="submit">Adicionar pessoa</button>
      </form>

      {erro && <p className="erro">{erro}</p>}

      {/* Listagem */}
      {carregando ? (
        <p className="aviso">Carregando…</p>
      ) : pessoas.length === 0 ? (
        <p className="aviso">Nenhuma pessoa cadastrada. Adicione a primeira acima.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>Id</th>
              <th>Nome</th>
              <th>Idade</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {pessoas.map((p) => (
              <tr key={p.id}>
                <td>{p.id}</td>
                <td>{p.nome}</td>
                <td>
                  {p.idade}
                  {/* Indicador visual da regra de negócio dos menores */}
                  {p.idade < 18 && <span className="tag">menor de idade</span>}
                </td>
                <td>
                  <button className="perigo" onClick={() => handleDeletar(p)}>
                    Excluir
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  );
}
