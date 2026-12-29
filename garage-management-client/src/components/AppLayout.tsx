import { Route, Routes, useLocation } from "react-router-dom"
import Sidebar from "./Sidebar"
import Customers from "../pages/Customers"
import CustomerDetails from "../pages/CustomerDetails"
import AddCustomer from "../pages/AddCustomer"
import AddVehicle from "../pages/AddVehicle"
import Vehicle from "../pages/Vehicle"
import VehicleBookings from "../pages/VehicleBookings"
import Bookings from "../pages/Bookings"
import EditCustomer from "../pages/EditCustomer"
import EditVehicle from "../pages/EditVehicle"
import CreateBooking from "../pages/CreateBooking"
import Mechanic from "../pages/Mechanic"
import Login from "../pages/Login"
import MechanicTasks from "../pages/MechanicTasks"
import Service from "../pages/Service"
import Dashboard from "../pages/Dashboard"

function AppLayout() {
  const location = useLocation()
  const isLoginPage = location.pathname === "/"
  const isMechanicPage = location.pathname.startsWith("/mechanictasks")

  return (
    <div className="app-layout">
      {!isLoginPage && !isMechanicPage && <Sidebar />}
      <main className={isLoginPage || isMechanicPage ? "login-content" : "main-content"}>
        <Routes>
          <Route path="/dashboard" element={<Dashboard />} />
          <Route path="/customers" element={<Customers />} />
          <Route path="/customers/:customerId" element={<CustomerDetails />} />
          <Route path="/customers/add" element={<AddCustomer />} />
          <Route path="/customers/:customerId/vehicles/add" element={<AddVehicle />} />
          <Route path="/vehicles" element={<Vehicle />} />
          <Route path="/vehicles/:vehicleId/bookings" element={<VehicleBookings />} />
          <Route path="/bookings" element={<Bookings />} />
          <Route path="/customers/:customerId/edit" element={<EditCustomer />} />
          <Route path="/vehicles/:vehicleId/edit" element={<EditVehicle />} />
          <Route path="/bookings/create" element={<CreateBooking />} />
          <Route path="/mechanics" element={<Mechanic />} />
          <Route path="/mechanictasks" element={<MechanicTasks />} />
          <Route path="/mechanictasks/:taskId/service" element={<Service />} />
          <Route path="/" element={<Login />} />
        </Routes>
      </main>
    </div>
  )
}

export default AppLayout