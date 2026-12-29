import { NavLink } from "react-router-dom"
import "./Sidebar.css"


function Sidebar() {
  return (
    <nav className="sidebar">
      <NavLink to="/dashboard">Dashboard</NavLink>
      <NavLink to="/customers">Customers</NavLink>
      <NavLink to="/vehicles">Vehicles</NavLink>
      <NavLink to="/bookings">Bookings</NavLink>
      <NavLink to="/mechanics">Mechanics</NavLink>
    </nav>
  )
}

export default Sidebar