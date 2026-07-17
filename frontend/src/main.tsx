/**
 * Ponto de entrada do front-end: monta o componente <App />
 * dentro da div#root do index.html.
 */

import React from 'react';
import ReactDOM from 'react-dom/client';
import App from './App';
import './index.css';

ReactDOM.createRoot(document.getElementById('root')!).render(
  // StrictMode ativa verificações extras em desenvolvimento
  // (efeitos rodam duas vezes de propósito para expor bugs).
  <React.StrictMode>
    <App />
  </React.StrictMode>
);
