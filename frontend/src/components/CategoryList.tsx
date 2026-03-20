import { useState, useEffect } from 'react'
import { apiGet } from '../api/client'

type Category = { id: string; name: string; description?: string; iconUrl?: string; isCalorieCalculator: boolean }

export function CategoryList({ onSelect }: { onSelect: (id: string | null) => void }) {
  const [categories, setCategories] = useState<Category[]>([])
  const [selected, setSelected] = useState<string | null>(null)
  useEffect(() => { apiGet<Category[]>('/categories').then(setCategories).catch(() => setCategories([])) }, [])
  const click = (id: string | null) => { setSelected(id); onSelect(id || undefined) }
  
  return (
    <div style={{ marginBottom: 24, width: '100%', maxWidth: '1200px', margin: '0 auto 24px' }}>
      {/* Категории с увеличенным расстоянием между рядами */}
      <div style={{ display: 'flex', flexWrap: 'wrap', gap: 16, justifyContent: 'center' }}>
        {categories.map(c => (
          <div key={c.id} style={{ display: 'flex', flexDirection: 'column', alignItems: 'center', gap: 4 }}>
            <button
              onClick={() => click(selected === c.id ? null : c.id)}
              className={selected === c.id ? 'btn-primary' : 'btn-outline'}
              style={{ fontSize: 0.9, minWidth: '100px' }}
            >
              {c.isCalorieCalculator ? '🧮 ' : ''}{c.name}
            </button>
            <div 
              style={{ 
                fontSize: '0.75rem', 
                color: 'var(--text)', 
                fontWeight: 'normal',
                textAlign: 'center',
                width: '100px',
                lineHeight: '1.2'
              }}
            >
              {c.name}
            </div>
          </div>
        ))}
      </div>
    </div>
  )
}
