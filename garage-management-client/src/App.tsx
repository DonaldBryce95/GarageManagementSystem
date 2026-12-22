import { BrowserRouter, Route, Routes } from "react-router-dom"
import Customers from "./pages/Customers"
import CustomerDetails from "./pages/CustomerDetails"
import AddCustomer from "./pages/AddCustomer"
import AddVehicle from "./pages/AddVehicle"
import Vehicle from "./pages/Vehicle"
import VehicleBookings from "./pages/VehicleBookings"
import Sidebar from "./components/Sidebar"
import "./App.css"
import Bookings from "./pages/Bookings"
import EditCustomer from "./pages/EditCustomer"
import EditVehicle from "./pages/EditVehicle"
import CreateBooking from "./pages/CreateBooking"
import Mechanic from "./pages/Mechanic"


function App() {
  return (
    <BrowserRouter>
      <Sidebar />
      <main className="main-content">
      <Routes>
        <Route path="/customers" element={< Customers />} />
        <Route path="/customers/:customerId" element={<CustomerDetails />} />
        <Route path="/customers/add" element={<AddCustomer />} />
        <Route path="/customers/:customerId/vehicles/add" element={<AddVehicle />} />
        <Route path="/vehicles" element={< Vehicle />} />
        <Route path="/vehicles/:vehicleId/bookings" element={<VehicleBookings />} />
        <Route path="/bookings" element={<Bookings />} />
        <Route path="/customers/:customerId/edit" element={<EditCustomer />} />
        <Route path="/vehicles/:vehicleId/edit" element={<EditVehicle />} />
        <Route path="/bookings/create" element={<CreateBooking />} />
        <Route path="/mechanics" element={<Mechanic />} />
      </Routes>
      </main>
    </BrowserRouter>
  )
}

export default App