import { Routes, Route, Navigate, useLocation } from 'react-router-dom'
import { Layout } from './components/Layout'
import { AdminLayout } from './components/AdminLayout'
import { HomePage } from './pages/HomePage'
import { LoginPage } from './pages/LoginPage'
import { RegistrationPage } from './pages/RegistrationPage'
import { PasswordResetPage } from './pages/PasswordResetPage'
import { ProfilePage } from './pages/ProfilePage'
import { RecipePage } from './pages/RecipePage'
import { AddRecipePage } from './pages/AddRecipePage'
import { FavoritesPage } from './pages/FavoritesPage'
import { SubscriptionsPage } from './pages/SubscriptionsPage'
import { SettingsPage } from './pages/SettingsPage'
import { AdminLoginPage } from './pages/AdminLoginPage'
import { AdminDashboardPage } from './pages/AdminDashboardPage'
import { AdminRecipesPage } from './pages/AdminRecipesPage'
import { AdminRecipeDetailsPage } from './pages/AdminRecipeDetailsPage'
import { AdminRecipeEditPage } from './pages/AdminRecipeEditPage'
import { AdminCategoriesPage } from './pages/AdminCategoriesPage'
import { AdminProductsPage } from './pages/AdminProductsPage'
import { AdminBannersPage } from './pages/AdminBannersPage'
import { AdminUsersPage } from './pages/AdminUsersPage'
import { AdminSettingsPage } from './pages/AdminSettingsPage'
import { AdminNotificationsPage } from './pages/AdminNotificationsPage'
import { useAuth } from './hooks/useAuth'
import { useAdminAuth } from './hooks/useAdminAuth'

function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const { token } = useAuth()
  const location = useLocation()
  if (!token) return <Navigate to={`/login?redirect=${encodeURIComponent(location.pathname + location.search)}`} replace />
  return <>{children}</>
}

function AdminProtectedRoute({ children }: { children: React.ReactNode }) {
  const { isAuthenticated, loading } = useAdminAuth()
  if (loading) return <div>Loading...</div>
  if (!isAuthenticated) return <Navigate to="/hide/admin/login" replace />
  return <>{children}</>
}

function App() {
  return (
    <Routes>
      <Route path="/" element={<Layout />}>
        <Route index element={<HomePage />} />
        <Route path="login" element={<LoginPage />} />
        <Route path="register" element={<RegistrationPage />} />
        <Route path="reset-password" element={<PasswordResetPage />} />
        <Route path="profile/:userName" element={<ProfilePage />} />
        <Route path="recipe/:id" element={<RecipePage />} />
        <Route path="favorites" element={<ProtectedRoute><FavoritesPage /></ProtectedRoute>} />
        <Route path="subscriptions" element={<ProtectedRoute><SubscriptionsPage /></ProtectedRoute>} />
        <Route path="add-recipe" element={<ProtectedRoute><AddRecipePage /></ProtectedRoute>} />
        <Route path="settings" element={<ProtectedRoute><SettingsPage /></ProtectedRoute>} />
      </Route>
      <Route path="/hide/admin/login" element={<AdminLoginPage />} />
      <Route path="/hide/admin/*" element={
        <AdminProtectedRoute>
          <AdminLayout />
        </AdminProtectedRoute>
      }>
        <Route index element={<Navigate to="/hide/admin/dashboard" replace />} />
        <Route path="dashboard" element={<AdminDashboardPage />} />
        <Route path="recipes" element={<AdminRecipesPage />} />
        <Route path="recipes/:id" element={<AdminRecipeDetailsPage />} />
        <Route path="recipes/:id/edit" element={<AdminRecipeEditPage />} />
        <Route path="categories" element={<AdminCategoriesPage />} />
        <Route path="products" element={<AdminProductsPage />} />
        <Route path="banners" element={<AdminBannersPage />} />
        <Route path="users" element={<AdminUsersPage />} />
        <Route path="settings" element={<AdminSettingsPage />} />
        <Route path="notifications" element={<AdminNotificationsPage />} />
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}

export default App
