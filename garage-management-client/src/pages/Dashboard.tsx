import { useState, useEffect } from "react"
import "./Dashboard.css"

type DashboardStatistics = {
  totalCustomers: number
  totalVehicles: number
  upcomingBookings: number
  pendingMechanicTasks: number
}

function Dashboard() {

  const [statistics, setStatistics] = useState<DashboardStatistics>({
    totalCustomers: 0,
    totalVehicles: 0,
    upcomingBookings: 0,
    pendingMechanicTasks: 0
  })
  const [statisticsError, setStatisticsError] = useState("")

  useEffect(() => {
    const token = localStorage.getItem("token")

    if (!token) {
      setStatisticsError("You must be logged in to view dashboard statistics.")
      return
    }

    const getStatistics = async () => {
      setStatisticsError("")

      try 
      {
        const response = await fetch(`/api/dashboard/statistics`, {
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`
          }
        })

        if(!response.ok)
        {
          setStatisticsError("Unable to get dashboard statistics.")
          return
        }

        const data = await response.json()

        setStatistics(data)
      }
      catch 
      {
        setStatisticsError("Unable to connect to server.")
      }
    }

    getStatistics()
  }, [])
  return (
    <div className="dashboard-page">
      <div className="dashboard-header">
        <h1>Dashboard</h1>
        <p>Garage overview</p>
      </div>

      {statisticsError && (
        <p className="validation-error">{statisticsError}</p>
      )}

      <div className="dashboard-stats">
        <div className="dashboard-card">
          <span>Total Customers</span>
          <h2>{statistics.totalCustomers}</h2>
        </div>

        <div className="dashboard-card">
          <span>Total Vehicles</span>
          <h2>{statistics.totalVehicles}</h2>
        </div>

        <div className="dashboard-card">
          <span>Upcoming Bookings</span>
          <h2>{statistics.upcomingBookings}</h2>
        </div>

        <div className="dashboard-card">
          <span>Pending Mechanic Tasks</span>
          <h2>{statistics.pendingMechanicTasks}</h2>
        </div>
      </div>
    </div>
  )
}

export default Dashboard