import { useState, useEffect } from 'react'

const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000'
const ENV_TOKEN = import.meta.env.VITE_DEMO_ADMIN_TOKEN || ''

async function fetchDemoToken(): Promise<string> {
  const res = await fetch(`${API_URL}/api/demotoken`)
  if (!res.ok) throw new Error('No se pudo obtener el token')
  const data = (await res.json()) as { token?: string }
  if (!data?.token) throw new Error('Token vacío')
  return data.token
}

export interface ZoneInput {
  name: string
  price: number
  capacity: number
}

const initialZone: ZoneInput = { name: '', price: 0, capacity: 0 }

export function RegisterEvent() {
  const [token, setToken] = useState(ENV_TOKEN)
  const [name, setName] = useState('')
  const [date, setDate] = useState('')
  const [location, setLocation] = useState('')
  const [zones, setZones] = useState<ZoneInput[]>([{ ...initialZone }])
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [loading, setLoading] = useState(false)
  const [success, setSuccess] = useState<string | null>(null)

  useEffect(() => {
    if (ENV_TOKEN) return
    fetchDemoToken().then(setToken).catch(() => {})
  }, [])

  const validate = (): boolean => {
    const e: Record<string, string> = {}
    if (!name.trim()) e.name = 'Nombre es requerido'
    if (!date) e.date = 'Fecha es requerida'
    if (!location.trim()) e.location = 'Ubicación es requerida'
    const validZones = zones.filter(z => z.name.trim() && z.capacity > 0 && z.price >= 0)
    if (validZones.length === 0) e.zones = 'Debe haber al menos una zona con nombre, capacidad > 0 y precio >= 0'
    zones.forEach((z, i) => {
      if (z.name.trim() && (z.capacity <= 0 || z.price < 0)) {
        e[`zone_${i}`] = 'Capacidad > 0 y precio >= 0'
      }
    })
    setErrors(e)
    return Object.keys(e).length === 0
  }

  const addZone = () => setZones([...zones, { ...initialZone }])

  const removeZone = (index: number) => {
    if (zones.length <= 1) return
    setZones(zones.filter((_, i) => i !== index))
  }

  const updateZone = (index: number, field: keyof ZoneInput, value: string | number) => {
    const next = [...zones]
    next[index] = { ...next[index], [field]: value }
    setZones(next)
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setSuccess(null)
    if (!validate()) return

    const payload = {
      name: name.trim(),
      date: new Date(date).toISOString(),
      location: location.trim(),
      zones: zones
        .filter(z => z.name.trim() && z.capacity > 0 && z.price >= 0)
        .map(z => ({ name: z.name.trim(), price: Number(z.price), capacity: Number(z.capacity) })),
    }

    setLoading(true)
    setErrors((e) => ({ ...e, submit: undefined }))

    const doPost = async (authToken: string) => {
      const res = await fetch(`${API_URL}/api/events`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${authToken}`,
        },
        body: JSON.stringify(payload),
      })
      if (!res.ok) {
        const text = await res.text()
        throw new Error(text || `HTTP ${res.status}`)
      }
      return res.json()
    }

    try {
      let authToken = token
      if (!authToken) {
        authToken = await fetchDemoToken()
        setToken(authToken)
      }

      let data: { eventId?: string }
      try {
        data = await doPost(authToken)
      } catch (firstErr) {
        const msg = firstErr instanceof Error ? firstErr.message : ''
        if (msg.includes('401') || msg.includes('Unauthorized')) {
          const newToken = await fetchDemoToken()
          setToken(newToken)
          data = await doPost(newToken)
        } else {
          throw firstErr
        }
      }

      setSuccess(`Evento creado con ID: ${data.eventId}`)
      setName('')
      setDate('')
      setLocation('')
      setZones([{ ...initialZone }])
    } catch (err) {
      const msg = err instanceof Error ? err.message : 'Error al crear el evento'
      const isUnauth = msg.includes('401') || msg.includes('Unauthorized')
      setErrors((e) => ({ ...e, submit: isUnauth ? 'No autorizado. Comprueba que la API esté en marcha.' : msg }))
    } finally {
      setLoading(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} className="bg-white rounded-lg shadow p-6 space-y-6">
      <h2 className="text-lg font-semibold text-slate-800">Registrar evento</h2>

      <div>
        <label className="block text-sm font-medium text-slate-700 mb-1">Nombre</label>
        <input
          type="text"
          value={name}
          onChange={e => setName(e.target.value)}
          className="w-full border border-slate-300 rounded px-3 py-2 focus:ring-2 focus:ring-slate-500 focus:border-slate-500"
          placeholder="Nombre del evento"
        />
        {errors.name && <p className="text-red-600 text-sm mt-1">{errors.name}</p>}
      </div>

      <div>
        <label className="block text-sm font-medium text-slate-700 mb-1">Fecha</label>
        <input
          type="datetime-local"
          value={date}
          onChange={e => setDate(e.target.value)}
          className="w-full border border-slate-300 rounded px-3 py-2 focus:ring-2 focus:ring-slate-500 focus:border-slate-500"
        />
        {errors.date && <p className="text-red-600 text-sm mt-1">{errors.date}</p>}
      </div>

      <div>
        <label className="block text-sm font-medium text-slate-700 mb-1">Ubicación</label>
        <input
          type="text"
          value={location}
          onChange={e => setLocation(e.target.value)}
          className="w-full border border-slate-300 rounded px-3 py-2 focus:ring-2 focus:ring-slate-500 focus:border-slate-500"
          placeholder="Lugar del evento"
        />
        {errors.location && <p className="text-red-600 text-sm mt-1">{errors.location}</p>}
      </div>

      <div>
        <div className="flex justify-between items-center mb-2">
          <label className="block text-sm font-medium text-slate-700">Zonas</label>
          <button
            type="button"
            onClick={addZone}
            className="text-sm text-slate-600 hover:text-slate-800 font-medium"
          >
            + Añadir zona
          </button>
        </div>
        {errors.zones && <p className="text-red-600 text-sm mb-2">{errors.zones}</p>}
        <div className="space-y-3">
          {zones.map((zone, i) => (
            <div key={i} className="flex gap-2 items-start flex-wrap border border-slate-200 rounded p-3 bg-slate-50">
              <input
                type="text"
                value={zone.name}
                onChange={e => updateZone(i, 'name', e.target.value)}
                placeholder="Nombre zona"
                className="flex-1 min-w-[120px] border border-slate-300 rounded px-2 py-1.5 text-sm"
              />
              <input
                type="number"
                min={0}
                step={0.01}
                value={zone.price}
                onChange={e => updateZone(i, 'price', e.target.value)}
                placeholder="Precio"
                className="w-24 border border-slate-300 rounded px-2 py-1.5 text-sm"
              />
              <input
                type="number"
                min={1}
                value={zone.capacity}
                onChange={e => updateZone(i, 'capacity', e.target.value)}
                placeholder="Capacidad"
                className="w-24 border border-slate-300 rounded px-2 py-1.5 text-sm"
              />
              <button
                type="button"
                onClick={() => removeZone(i)}
                disabled={zones.length === 1}
                className="text-red-600 hover:underline disabled:opacity-50 text-sm"
              >
                Quitar
              </button>
              {errors[`zone_${i}`] && <p className="text-red-600 text-sm w-full">{errors[`zone_${i}`]}</p>}
            </div>
          ))}
        </div>
      </div>

      {errors.submit && <p className="text-red-600 text-sm">{errors.submit}</p>}
      {success && <p className="text-green-600 text-sm font-medium">{success}</p>}

      <button
        type="submit"
        disabled={loading}
        className="w-full bg-slate-800 text-white py-2 rounded font-medium hover:bg-slate-700 disabled:opacity-50"
      >
        {loading ? 'Creando...' : 'Crear evento'}
      </button>
    </form>
  )
}
