import { useEffect, useState } from "react"
import { useNavigate } from "react-router-dom"
import './Vehicle.css'

type Vehicle = {
  vehicleId: number
  customerId: number
  make: string
  model: string
  registrationNumber: string
  firstName: string
  lastName: string
}

function Vehicle() {

  const [vehicleError, setVehicleError] = useState("")
  const [vehicles, setVehicles] = useState<Vehicle[]>([])

  const navigate = useNavigate()

  useEffect(() => {
    const token = localStorage.getItem("token")

    if (!token) {
      setVehicleError("You must be logged in to view vehicle details.")
      return
    }
    const getVehicles = async () => {

      setVehicleError("")

      try
      {
        const response = await fetch (`/api/vehicles`, {
          headers: { 
            Authorization: `Bearer ${token}`
          }
        }
        )

        if(!response.ok)
        {
          setVehicleError("Unable to get vehicles.")
          return
        }

        const data = await response.json()

        setVehicles(data)
      }
      catch 
      {
        setVehicleError("Unable to connect to server.")
      }
    }

    getVehicles()
  }, [])
  return (
    <div className="vehicle-page">
    {vehicleError && (
      <p className="validation-error">
        {vehicleError}
      </p>
    )}

    <div className="vehicle-header">
      <h1>Vehicles</h1>
    </div>

    {vehicles.map(vehicle => (
      <div
        className="vehicle-list-card"
        key={vehicle.vehicleId}
      >
        <div>
          <span>Customer</span>
          <p>{vehicle.firstName} {vehicle.lastName}</p>
        </div>

        <div>
          <span>Vehicle</span>
          <p>{vehicle.make} {vehicle.model}</p>
        </div>

        <div>
          <span>Registration Number</span>
          <p>{vehicle.registrationNumber}</p>
        </div>
        <button
          className="edit-vehicle-button"
          onClick={() => navigate(`/vehicles/${vehicle.vehicleId}/edit`)}
        >
          Edit Vehicle
        </button>
        <button
          className="vehicle-bookings-button"
          onClick={() => navigate(`/vehicles/${vehicle.vehicleId}/bookings`)}
        >
          Bookings
        </button>
      </div>
    ))}
  </div>
  )
}

export default Vehicle