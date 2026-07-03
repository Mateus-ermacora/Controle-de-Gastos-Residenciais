import { FormEvent, useEffect, useMemo, useState } from 'react';

type Person = {
  id: string;
  name: string;
  age: number;
};

type TransactionType = 'despesa' | 'receita';

type Transaction = {
  id: string;
  personId: string;
  description: string;
  value: number;
  type: TransactionType;
  createdAt: string;
};

type Totals = {
  totalIncome: number;
  totalExpense: number;
  balance: number;
};

const apiBase = 'http://localhost:5000/api';

function App() {
  const [people, setPeople] = useState<Person[]>([]);
  const [transactions, setTransactions] = useState<Transaction[]>([]);
  const [totals, setTotals] = useState<Totals>({ totalIncome: 0, totalExpense: 0, balance: 0 });
  const [personName, setPersonName] = useState('');
  const [personAge, setPersonAge] = useState('');
  const [transactionDescription, setTransactionDescription] = useState('');
  const [transactionValue, setTransactionValue] = useState('');
  const [transactionType, setTransactionType] = useState<TransactionType>('despesa');
  const [transactionPersonId, setTransactionPersonId] = useState('');
  const [errorMessage, setErrorMessage] = useState('');

  const personOptions = useMemo(
    () => [
      { label: 'Selecione uma pessoa', value: '' },
      ...people.map((person) => ({ label: `${person.name} (${person.age} anos)`, value: person.id })),
    ],
    [people],
  );

  const loadData = async () => {
    try {
      const peopleResponse = await fetch(`${apiBase}/people`);
      const peopleData = await peopleResponse.json();
      setPeople(peopleData);

      const transactionsResponse = await fetch(`${apiBase}/transactions`);
      const transactionsData = await transactionsResponse.json();
      setTransactions(transactionsData);

      const totalsResponse = await fetch(`${apiBase}/totals`);
      const totalsData = await totalsResponse.json();
      setTotals(totalsData);
    } catch (error) {
      setErrorMessage('Não foi possível carregar os dados do backend. Verifique se a API está em execução.');
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const handleCreatePerson = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setErrorMessage('');

    const ageNumber = Number(personAge);
    if (!personName.trim() || Number.isNaN(ageNumber) || ageNumber < 0) {
      setErrorMessage('Informe nome e idade válidos.');
      return;
    }

    const response = await fetch(`${apiBase}/people`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ name: personName, age: ageNumber }),
    });

    if (!response.ok) {
      const body = await response.json();
      setErrorMessage(body.message || 'Erro ao cadastrar pessoa.');
      return;
    }

    setPersonName('');
    setPersonAge('');
    await loadData();
  };

  const handleDeletePerson = async (id: string) => {
    setErrorMessage('');
    const response = await fetch(`${apiBase}/people/${id}`, { method: 'DELETE' });
    if (!response.ok) {
      const body = await response.json();
      setErrorMessage(body.message || 'Erro ao excluir pessoa.');
      return;
    }
    await loadData();
  };

  const handleCreateTransaction = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setErrorMessage('');

    const valueNumber = Number(transactionValue);
    if (!transactionPersonId || !transactionDescription.trim() || Number.isNaN(valueNumber) || valueNumber <= 0) {
      setErrorMessage('Informe pessoa, descrição e valor válidos.');
      return;
    }

    const response = await fetch(`${apiBase}/transactions`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        personId: transactionPersonId,
        description: transactionDescription,
        value: valueNumber,
        type: transactionType,
      }),
    });

    if (!response.ok) {
      const body = await response.json();
      setErrorMessage(body.message || 'Erro ao cadastrar transação.');
      return;
    }

    setTransactionDescription('');
    setTransactionValue('');
    setTransactionType('despesa');
    setTransactionPersonId('');
    await loadData();
  };

  return (
    <div className="app-container">
      <h1>Controle de Gastos Residenciais</h1>

      {errorMessage && <div className="error-box">{errorMessage}</div>}

      <section>
        <h2>Cadastro de Pessoas</h2>
        <form onSubmit={handleCreatePerson} className="form-grid">
          <label>
            Nome
            <input value={personName} onChange={(event) => setPersonName(event.target.value)} />
          </label>
          <label>
            Idade
            <input value={personAge} onChange={(event) => setPersonAge(event.target.value)} type="number" min="0" />
          </label>
          <button type="submit">Cadastrar Pessoa</button>
        </form>

        <div className="list-card">
          <h3>Pessoas cadastradas</h3>
          <table>
            <thead>
              <tr>
                <th>Nome</th>
                <th>Idade</th>
                <th>Ações</th>
              </tr>
            </thead>
            <tbody>
              {people.map((person) => (
                <tr key={person.id}>
                  <td>{person.name}</td>
                  <td>{person.age}</td>
                  <td>
                    <button className="danger" type="button" onClick={() => handleDeletePerson(person.id)}>
                      Excluir
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>

      <section>
        <h2>Cadastro de Transações</h2>
        <form onSubmit={handleCreateTransaction} className="form-grid">
          <label>
            Pessoa
            <select value={transactionPersonId} onChange={(event) => setTransactionPersonId(event.target.value)}>
              {personOptions.map((option) => (
                <option key={option.value} value={option.value}>
                  {option.label}
                </option>
              ))}
            </select>
          </label>
          <label>
            Tipo
            <select value={transactionType} onChange={(event) => setTransactionType(event.target.value as TransactionType)}>
              <option value="despesa">Despesa</option>
              <option value="receita">Receita</option>
            </select>
          </label>
          <label>
            Descrição
            <input value={transactionDescription} onChange={(event) => setTransactionDescription(event.target.value)} />
          </label>
          <label>
            Valor
            <input value={transactionValue} onChange={(event) => setTransactionValue(event.target.value)} type="number" min="0.01" step="0.01" />
          </label>
          <button type="submit">Cadastrar Transação</button>
        </form>

        <div className="list-card">
          <h3>Transações cadastradas</h3>
          <table>
            <thead>
              <tr>
                <th>Descrição</th>
                <th>Valor</th>
                <th>Tipo</th>
                <th>Pessoa</th>
                <th>Data</th>
              </tr>
            </thead>
            <tbody>
              {transactions.map((transaction) => {
                const person = people.find((p) => p.id === transaction.personId);
                return (
                  <tr key={transaction.id}>
                    <td>{transaction.description}</td>
                    <td>{new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(transaction.value)}</td>
                    <td>{transaction.type}</td>
                    <td>{person ? person.name : 'Pessoa removida'}</td>
                    <td>{new Date(transaction.createdAt).toLocaleString('pt-BR')}</td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </section>

      <section className="totals-card">
        <h2>Totais</h2>
        <div className="totals-row">
          <div>
            <strong>Receita:</strong> R$ {totals.totalIncome.toFixed(2)}
          </div>
          <div>
            <strong>Despesa:</strong> R$ {totals.totalExpense.toFixed(2)}
          </div>
          <div>
            <strong>Saldo:</strong> R$ {totals.balance.toFixed(2)}
          </div>
        </div>
      </section>
    </div>
  );
}

export default App;
