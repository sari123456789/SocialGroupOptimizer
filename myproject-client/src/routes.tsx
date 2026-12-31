import { Navigate, Route, Routes } from 'react-router-dom'
import { ProtectedRoute } from './components/layout/ProtectedRoute'
import { AssignmentDetailPage } from './pages/AssignmentDetailPage'
import { CreateAssignmentPage } from './pages/CreateAssignmentPage'
import { DashboardPage } from './pages/DashboardPage'
import { LoginPage } from './pages/LoginPage'
import { ParticipantsPage } from './pages/ParticipantsPage'
import { ProjectMapPage } from './pages/ProjectMapPage'

export function AppRoutes() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route path="/project-map" element={<ProjectMapPage />} />

      <Route element={<ProtectedRoute />}>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/participants" element={<ParticipantsPage />} />
        <Route path="/assignments/new" element={<CreateAssignmentPage />} />
        <Route
          path="/assignments/:assignmentId"
          element={<AssignmentDetailPage />}
        />
      </Route>

      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}
