/**
 * Componente raiz da aplicação.
 * Organiza as três telas do desafio em abas: Pessoas, Transações e Totais.
 *
 * Detalhe de implementação: cada aba é montada apenas quando selecionada
 * (renderização condicional). Como os componentes buscam seus dados no
 * useEffect de montagem, trocar de aba sempre traz dados atualizados —
 * ex.: os Totais refletem imediatamente uma transação recém-criada.
 */

import { useState } from 'react';
import { Pessoas } from './components/Pessoas';
import { Totais } from './components/Totais';
import { Transacoes } from './components/Transacoes';

/** Abas disponíveis. Um union type restringe os valores possíveis. */
type Aba = 'pessoas' | 'transacoes' | 'totais';

export default function App() {
  const [abaAtiva, setAbaAtiva] = useState<Aba>('pessoas');

  /** Facilita renderizar os botões de navegação sem repetição. */
  const abas: { id: Aba; rotulo: string }[] = [
    { id: 'pessoas', rotulo: 'Pessoas' },
    { id: 'transacoes', rotulo: 'Transações' },
    { id: 'totais', rotulo: 'Totais' },
  ];

  return (
    <div className="container">
      <header>
        <h1>Controle de Gastos Residenciais</h1>
        <nav>
          {abas.map((aba) => (
            <button
              key={aba.id}
              className={abaAtiva === aba.id ? 'aba ativa' : 'aba'}
              onClick={() => setAbaAtiva(aba.id)}
            >
              {aba.rotulo}
            </button>
          ))}
        </nav>
      </header>

      <main>
        {abaAtiva === 'pessoas' && <Pessoas />}
        {abaAtiva === 'transacoes' && <Transacoes />}
        {abaAtiva === 'totais' && <Totais />}
      </main>
    </div>
  );
}
