import { RegisterEvent } from './pages/RegisterEvent'

function App() {
  return (
    <div className="min-h-screen bg-slate-50">
      <header className="bg-slate-800 text-white py-4 px-6 shadow">
        <h1 className="text-xl font-semibold">Eventos - Registro</h1>
      </header>
      <main className="max-w-2xl mx-auto py-8 px-4">
        <RegisterEvent />
      </main>
    </div>
  )
}

export default App
