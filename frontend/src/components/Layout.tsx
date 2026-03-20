import { Outlet } from 'react-router-dom'
import { Header } from './Header'
import { AuthProvider } from '../hooks/useAuth'
import { useEffect, useState } from 'react'
import { useAuth } from '../hooks/useAuth'

function MaintenanceGate() {
  const { token } = useAuth()
  const [loading, setLoading] = useState(true)
  const [enabled, setEnabled] = useState(false)
  const [allowed, setAllowed] = useState(true)
  const [message, setMessage] = useState('')

  useEffect(() => {
    let cancelled = false
    const load = async () => {
      try {
        const r = await fetch('/api/sitesettings/maintenance', {
          headers: token ? { Authorization: `Bearer ${token}` } : undefined
        })
        if (!r.ok) throw new Error('Failed')
        const data = await r.json() as { enabled: boolean; allowed: boolean; message: string }
        if (cancelled) return
        setEnabled(!!data.enabled)
        setAllowed(!!data.allowed)
        setMessage(data.message || '')
      } catch {
        if (cancelled) return
        setEnabled(false)
        setAllowed(true)
      } finally {
        if (!cancelled) setLoading(false)
      }
    }

    load()
    return () => { cancelled = true }
  }, [token])

  if (loading) return <main style={{ flex: 1 }}><Outlet /></main>

  return (
    <>
      {enabled && (
        <div style={{
          width: '100%',
          background: '#111827',
          color: '#fff',
          padding: '10px 14px',
          fontSize: 14,
          textAlign: 'center'
        }}>
          {message}
        </div>
      )}

      {enabled && !allowed ? (
        <main style={{ flex: 1, display: 'flex', alignItems: 'center', justifyContent: 'center', padding: 24 }}>
          <div style={{
            maxWidth: 760,
            width: '100%',
            border: '1px solid var(--border)',
            borderRadius: 14,
            padding: 24,
            background: 'var(--card, #fff)'
          }}>
            <h1 style={{ marginTop: 0, marginBottom: 10 }}>Технические работы</h1>
            <div style={{ color: 'var(--text-muted)', whiteSpace: 'pre-wrap' }}>{message}</div>
          </div>
        </main>
      ) : (
        <main style={{ flex: 1 }}><Outlet /></main>
      )}
    </>
  )
}

export function Layout() {
  return (
    <AuthProvider>
      <div style={{ minHeight: '100vh', display: 'flex', flexDirection: 'column' }}>
        <Header />
        <MaintenanceGate />
      </div>
    </AuthProvider>
  )
}
