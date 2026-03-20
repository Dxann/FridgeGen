import { useState } from 'react'

type Filters = { categoryId?: string; productIds?: string[]; maxCalories?: number; maxCookingTime?: number; sortBy?: string }

export function FilterPanel({ filters, onChange }: { filters: Filters; onChange: (f: Filters) => void }) {
  const [sortBy, setSortBy] = useState(filters.sortBy === 'Likes' ? 'likes' : 'newest')
  
  const toggleSort = () => {
    const newSort = sortBy === 'newest' ? 'likes' : 'newest'
    setSortBy(newSort)
    onChange({ ...filters, sortBy: newSort === 'likes' ? 'Likes' : 'Newest' })
  }

  return (
    <div style={{ 
      display: 'flex', 
      flexWrap: 'wrap', 
      gap: 16, 
      marginBottom: 10, 
      alignItems: 'center',
      padding: '20px 0',
      justifyContent: 'center'
    }}>
      <span style={{ 
        fontSize: '1rem', 
        fontWeight: '500', 
        color: 'var(--text)',
        marginRight: 8
      }}>
        Сортировка:
      </span>
      
      <button
        onClick={toggleSort}
        style={{
          background: 'linear-gradient(135deg, var(--gradient-start), var(--gradient-end))',
          color: 'white',
          border: 'none',
          padding: '10px 20px',
          borderRadius: 'var(--radius)',
          fontSize: '0.95rem',
          fontWeight: '500',
          cursor: 'pointer',
          transition: 'all 0.3s ease',
          minWidth: '140px',
          textAlign: 'center'
        }}
      >
        {sortBy === 'newest' ? 'по новизне' : 'по лайкам'}
      </button>

      <span style={{ 
        fontSize: '1rem', 
        fontWeight: '500', 
        color: 'var(--text)',
        marginRight: 8,
        whiteSpace: 'nowrap'
      }}>
        Макс. калорий:
      </span>
      
      <input 
        type="number" 
        placeholder="не указано" 
        value={filters.maxCalories || ''} 
        onChange={e => onChange({ ...filters, maxCalories: e.target.value ? Number(e.target.value) : undefined })} 
        style={{ 
          width: 120, 
          padding: '10px 16px',
          borderRadius: 'var(--radius)',
          border: '2px solid transparent',
          background: 'linear-gradient(white, white) padding-box, linear-gradient(135deg, var(--gradient-start), var(--gradient-end)) border-box',
          fontSize: '0.95rem',
          transition: 'all 0.3s ease',
          outline: 'none'
        }} 
      />

      <span style={{ 
        fontSize: '1rem', 
        fontWeight: '500', 
        color: 'var(--text)',
        marginRight: 8,
        whiteSpace: 'nowrap'
      }}>
        Время готовки до:
      </span>
      
      <input 
        type="number" 
        placeholder="не указано" 
        value={filters.maxCookingTime || ''} 
        onChange={e => onChange({ ...filters, maxCookingTime: e.target.value ? Number(e.target.value) : undefined })} 
        style={{ 
          width: 120, 
          padding: '10px 16px',
          borderRadius: 'var(--radius)',
          border: '2px solid transparent',
          background: 'linear-gradient(white, white) padding-box, linear-gradient(135deg, var(--gradient-start), var(--gradient-end)) border-box',
          fontSize: '0.95rem',
          transition: 'all 0.3s ease',
          outline: 'none'
        }} 
      />
    </div>
  )
}
