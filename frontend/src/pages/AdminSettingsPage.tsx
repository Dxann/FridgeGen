import { useState, useEffect } from 'react'
import { useAdminAuth } from '../hooks/useAdminAuth'
import './AdminSettingsPage.css'

interface Settings {
  [key: string]: string
}

export function AdminSettingsPage() {
  const { getAuthHeaders, hasPermission } = useAdminAuth()
  const [settings, setSettings] = useState<Settings>({})
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [saving, setSaving] = useState(false)
  const [hasChanges, setHasChanges] = useState(false)

  useEffect(() => {
    fetchSettings()
  }, [])

  const fetchSettings = async () => {
    try {
      const response = await fetch('/api/admin/settings', {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data = await response.json()
        setSettings(data.settings || {})
      } else {
        setError('Не удалось загрузить настройки')
      }
    } catch (err) {
      setError('Ошибка сети')
    } finally {
      setLoading(false)
    }
  }

  const handleFileUpload = async (key: string, file: File) => {
    if (!hasPermission(8)) {
      setError('Нет прав для управления настройками')
      return
    }

    // Проверяем, что это SVG файл
    if (!file.name.toLowerCase().endsWith('.svg')) {
      setError('Можно загружать только SVG файлы')
      return
    }

    console.log('Uploading file:', file.name, 'for key:', key)

    const formData = new FormData()
    formData.append('file', file)
    formData.append('key', key)

    try {
      console.log('Sending request to /api/admin/settings/upload')
      const response = await fetch('/api/admin/settings/upload', {
        method: 'POST',
        headers: getAuthHeaders(),
        body: formData
      })

      console.log('Response status:', response.status)

      if (response.ok) {
        const data = await response.json()
        console.log('Upload successful:', data)
        setSettings(prev => ({
          ...prev,
          [key]: data.url
        }))
        setHasChanges(false) // Сбрасываем флаг изменений, т.к. файл уже сохранен
        setError('')
      } else {
        const data = await response.json()
        console.error('Upload failed:', data)
        setError(data.error || 'Не удалось загрузить файл')
      }
    } catch (err) {
      console.error('Upload error:', err)
      setError('Ошибка сети при загрузке файла')
    }
  }

  const handleSettingChange = (key: string, value: string) => {
    setSettings(prev => ({
      ...prev,
      [key]: value
    }))
    setHasChanges(true)
  }

  const handleSaveAll = async () => {
    if (!hasPermission(8)) {
      setError('Нет прав для управления настройками')
      return
    }

    setSaving(true)
    try {
      const response = await fetch('/api/admin/settings', {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeaders()
        },
        body: JSON.stringify({ settings })
      })

      if (response.ok) {
        setHasChanges(false)
        setError('')
      } else {
        const data = await response.json()
        setError(data.error || 'Не удалось сохранить настройки')
      }
    } catch (err) {
      setError('Ошибка сети')
    } finally {
      setSaving(false)
    }
  }

  const handleSaveSingle = async (key: string, value: string) => {
    if (!hasPermission(8)) {
      setError('Нет прав для управления настройками')
      return
    }

    try {
      const response = await fetch(`/api/admin/settings/${key}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeaders()
        },
        body: JSON.stringify({ value })
      })

      if (!response.ok) {
        const data = await response.json()
        setError(data.error || 'Не удалось сохранить настройку')
      }
    } catch (err) {
      setError('Ошибка сети')
    }
  }

  const settingGroups = [
    {
      title: 'Основные настройки',
      settings: [
        { key: 'SiteName', label: 'Название сайта', type: 'text', description: 'Отображаемое название сайта' },
        { key: 'SiteDescription', label: 'Описание сайта', type: 'textarea', description: 'Краткое описание проекта' },
        { key: 'SiteKeywords', label: 'SEO ключевые слова', type: 'text', description: 'Ключевые слова через запятую' },
      ]
    },
    {
      title: 'Лого и иконки',
      settings: [
        { key: 'SiteLogoSvg', label: 'Лого сайта (SVG)', type: 'file', description: 'Загрузите SVG файл лого для отображения в браузере' },
        { key: 'SiteFaviconSvg', label: 'Favicon (SVG)', type: 'file', description: 'Загрузите SVG файл для иконки во вкладке браузера' },
      ]
    },
    {
      title: 'Документы и политика',
      settings: [
        { key: 'UserAgreementUrl', label: 'Ссылка на пользовательское соглашение', type: 'url', description: 'URL на страницу соглашения' },
        { key: 'PrivacyPolicyUrl', label: 'Ссылка на политику конфиденциальности', type: 'url', description: 'URL на страницу политики' },
        { key: 'ContactEmail', label: 'Контактный email', type: 'email', description: 'Публичный email для связи' },
      ]
    },
    {
      title: 'Контент',
      settings: [
        { key: 'MaxRecipeImages', label: 'Макс. фото в рецепте', type: 'number', description: 'Максимальное количество изображений' },
        { key: 'RecipeDescriptionMaxLength', label: 'Макс. длина описания рецепта', type: 'number', description: 'Максимум символов в кратком описании' },
        { key: 'AllowUserRegistration', label: 'Разрешить регистрацию', type: 'checkbox', description: 'Разрешить создание новых аккаунтов' },
      ]
    },
    {
      title: 'Интерфейс',
      settings: [
        { key: 'HomePageBannerCount', label: 'Кол-во баннеров на главной', type: 'number', description: 'Сколько баннеров показывать' },
        { key: 'RecipesPerPage', label: 'Рецептов на странице', type: 'number', description: 'Сколько рецептов выводить на странице' },
        { key: 'EnableDarkMode', label: 'Тёмная тема', type: 'checkbox', description: 'Разрешить переключение темы' },
      ]
    },
    {
      title: 'Уведомления',
      settings: [
        { key: 'EmailNotificationsEnabled', label: 'Email-уведомления', type: 'checkbox', description: 'Включить email-уведомления' },
        { key: 'NotificationRetentionDays', label: 'Хранить уведомления (дней)', type: 'number', description: 'Сколько дней хранить уведомления в БД' },
      ]
    },
    {
      title: 'Технические работы',
      settings: [
        { key: 'MaintenanceModeEnabled', label: 'Включить техработы', type: 'checkbox', description: 'Показывать плашку и ограничить доступ к сайту' },
        { key: 'MaintenanceModeMessage', label: 'Текст в плашке', type: 'textarea', description: 'Сообщение пользователям о техработах' },
        { key: 'MaintenanceModeWhitelist', label: 'Whitelist @username', type: 'textarea', description: 'Пользователи, которым разрешён доступ во время техработ (через пробел/запятую/перенос строки)' },
      ]
    }
  ]

  if (loading) {
    return <div className="admin-loading">Загрузка настроек...</div>
  }

  return (
    <div className="admin-settings">
      <div className="admin-settings-header">
        <h1>Настройки сайта</h1>
        {hasPermission(8) && (
          <div className="header-actions">
            {hasChanges && <span className="changes-indicator">Есть несохранённые изменения</span>}
            <button 
              onClick={handleSaveAll}
              disabled={saving || !hasChanges}
              className="btn-save-all"
            >
              {saving ? 'Сохранение...' : 'Сохранить изменения'}
            </button>
          </div>
        )}
      </div>

      {error && <div className="admin-error">{error}</div>}

      <div className="settings-container">
        {settingGroups.map((group, groupIndex) => (
          <div key={groupIndex} className="settings-group">
            <h2>{group.title}</h2>
            <div className="settings-grid">
              {group.settings.map((setting) => (
                <div key={setting.key} className="setting-item">
                  <div className="setting-header">
                    <label htmlFor={setting.key} className="setting-label">
                      {setting.label}
                    </label>
                    {setting.description && (
                      <span className="setting-description">{setting.description}</span>
                    )}
                  </div>
                  
                  <div className="setting-input">
                    {setting.type === 'textarea' ? (
                      <textarea
                        id={setting.key}
                        value={settings[setting.key] || ''}
                        onChange={(e) => handleSettingChange(setting.key, e.target.value)}
                        onBlur={() => handleSaveSingle(setting.key, settings[setting.key] || '')}
                        disabled={!hasPermission(8)}
                        rows={3}
                      />
                    ) : setting.type === 'checkbox' ? (
                      <label className="checkbox-label">
                        <input
                          type="checkbox"
                          checked={settings[setting.key] === 'true'}
                          onChange={(e) => {
                            const value = e.target.checked.toString()
                            handleSettingChange(setting.key, value)
                            handleSaveSingle(setting.key, value)
                          }}
                          disabled={!hasPermission(8)}
                        />
                        <span className="checkbox-slider"></span>
                      </label>
                    ) : setting.type === 'file' ? (
                      <div className="file-upload-container">
                        <input
                          type="file"
                          id={setting.key}
                          accept=".svg"
                          onChange={(e) => {
                            const file = e.target.files?.[0]
                            if (file) {
                              handleFileUpload(setting.key, file)
                            }
                          }}
                          disabled={!hasPermission(8)}
                          className="file-input"
                        />
                        {settings[setting.key] && (
                          <div className="file-preview">
                            <img 
                              src={settings[setting.key]} 
                              alt="Preview" 
                              style={{ maxWidth: '100px', maxHeight: '50px' }}
                              onError={(e) => {
                                console.error('Failed to load image:', settings[setting.key])
                                e.currentTarget.style.display = 'none'
                              }}
                              onLoad={() => {
                                console.log('Image loaded successfully:', settings[setting.key])
                              }}
                            />
                            <span style={{ fontSize: '12px', color: '#666', marginLeft: '8px' }}>
                              {settings[setting.key]}
                            </span>
                            <button 
                              type="button"
                              onClick={() => {
                                setSettings(prev => ({ ...prev, [setting.key]: '' }))
                                handleSaveSingle(setting.key, '')
                              }}
                              className="btn-remove-file"
                            >
                              Удалить
                            </button>
                          </div>
                        )}
                      </div>
                    ) : (
                      <input
                        type={setting.type}
                        id={setting.key}
                        value={settings[setting.key] || ''}
                        onChange={(e) => handleSettingChange(setting.key, e.target.value)}
                        onBlur={() => handleSaveSingle(setting.key, settings[setting.key] || '')}
                        disabled={!hasPermission(8)}
                      />
                    )}
                  </div>
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>

      {hasPermission(8) && hasChanges && (
        <div className="settings-footer">
          <button 
            onClick={handleSaveAll}
            disabled={saving}
            className="btn-save-all btn-large"
          >
            {saving ? 'Сохранение...' : 'Сохранить изменения'}
          </button>
        </div>
      )}
    </div>
  )
}
