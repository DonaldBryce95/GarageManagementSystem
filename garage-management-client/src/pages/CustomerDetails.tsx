import { useEffect, useState } from "react"
import { useParams, useNavigate } from "react-router-dom"
import './CustomerDetails.css'

type Customer = {
  customerId: number
  firstName: string
  lastName: string
  email: string
  phoneNumber: string
  vehicles: Vehicle[]
}

type Vehicle = {
  vehicleId: number
  make: string
  model: string
  registrationNumber: string
}

function CustomerDetails() {

  const [customer, setCustomer] = useState<Customer | null>(null)
  const [customerError, setCustomerError] = useState("")

  const { customerId } = useParams()

  const navigate = useNavigate()

  useEffect(() => {
    const getCustomerDetails = async () => {
      setCustomer(null)
      setCustomerError("")

      const token = localStorage.getItem("token")

      if (!token) {
        setCustomerError("You must be logged in to view customer details.")
        return
      }

      const id = Number(customerId)

      if (!Number.isInteger(id) || id <= 0) {
        setCustomerError("Invalid customer ID.")
        return
      }

      try
      {
        const response = await fetch(`/api/customers/${id}`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
        )

        if(!response.ok)
        {
          setCustomerError("Unable to get customer.")
          return
        }

        const data = await response.json()

        setCustomer(data)
      }
      catch
      {
        setCustomerError("Unable to connect to server")
      }
    }

    getCustomerDetails()
  }, [customerId])
  return (
    <div className="customer-details-page">
      {customerError && <p>{customerError}</p>}

      {customer && (
        <>
          <div className="customer-details-header">
            <h1>Customer Details</h1>

            <div className="customer-details-actions">
              <button
                className="edit-customer-button"
                onClick={() => navigate(`/customers/${customerId}/edit`)}
              >
                Edit Customer
              </button>

              <button
                className="add-customer-button"
                onClick={() => navigate(`/customers/${customerId}/vehicles/add`)}
              >
                Add Vehicle
              </button>
            </div>
          </div>

          <div className="customer-card">
            <div>
              <span>Name</span>
              <p>{customer.firstName} {customer.lastName}</p>
            </div>

            <div>
              <span>Email</span>
              <p>{customer.email}</p>
            </div>

            <div>
              <span>Phone Number</span>
              <p>{customer.phoneNumber}</p>
            </div>
          </div>

          <h2>Vehicles</h2>

          {customer.vehicles.length === 0 && (
            <p>No vehicles registered for this customer.</p>
          )}

          {customer.vehicles.map(vehicle => (
            <div
              className="vehicle-card"
              key={vehicle.vehicleId}
              onClick={() => navigate(`/vehicles/${vehicle.vehicleId}/bookings`)}
            >
              <div>
                <span>Vehicle</span>
                <p>{vehicle.make} {vehicle.model}</p>
              </div>

              <div>
                <span>Registration Number</span>
                <p>{vehicle.registrationNumber}</p>
              </div>
            </div>
          ))}
        </>
      )}
    </div>
  )
}

export default CustomerDetails