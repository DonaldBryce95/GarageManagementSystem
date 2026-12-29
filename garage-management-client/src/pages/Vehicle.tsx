import { useEffect, useState } from "react"
import { useNavigate } from "react-router-dom"
import './Vehicle.css'

type PagedResult<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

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
  const [vehicles, setVehicles] = useState<PagedResult<Vehicle> | null>(null)
  const [page, setPage] = useState(1)
  const [pageSize] = useState(9)
  const [searchTerm, setSearchTerm] = useState("")
  const [debouncedSearchTerm, setDebouncedSearchTerm] = useState("")

  const navigate = useNavigate()

  useEffect(() => {
    const timeout = setTimeout(() => {
      setDebouncedSearchTerm(searchTerm)
      setPage(1)
    }, 300)

    return () => clearTimeout(timeout)
  }, [searchTerm])

  useEffect(() => {
    const token = localStorage.getItem("token")

    if (!token) {
      setVehicleError("You must be logged in to view vehicle details.")
      return
    }
    const getVehicles = async () => {
      setVehicleError("")
      setVehicles(null)

      const url = debouncedSearchTerm
        ? `/api/vehicles/search?page=${page}&pageSize=${pageSize}&searchTerm=${encodeURIComponent(debouncedSearchTerm)}`
        : `/api/vehicles?page=${page}&pageSize=${pageSize}`

      try
      {
        const response = await fetch (url, {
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
  }, [page, pageSize, debouncedSearchTerm])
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

    <div className="vehicle-search">
      <input
        type="text"
        placeholder="Search vehicles by registration, make or model..."
        value={searchTerm}
        onChange={e => setSearchTerm(e.target.value)}
      />
    </div>
    
    {!vehicleError && vehicles?.items.length === 0 && (
      <p>No vehicles found.</p>
    )}
    

    {vehicles?.items.map(vehicle => (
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
    <div className="pagination">
      <button
        disabled={page === 1}
        onClick={() => setPage(page - 1)}
      >
        Previous
      </button>

      <span>
        Page {vehicles?.page ?? 1} of {vehicles?.totalPages ?? 1}
      </span>

      <button
        disabled={!vehicles || page >= vehicles.totalPages}
        onClick={() => setPage(page + 1)}
      >
        Next
      </button>
    </div>
  </div>
  )
}

export default Vehicle