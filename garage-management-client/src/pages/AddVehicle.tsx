import { useParams } from "react-router-dom"
import { useEffect, useState } from "react"
import './AddVehicle.css'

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

function AddVehicle() {

  const [customer, setCustomer] = useState<Customer | null>(null)
  const [customerError, setCustomerError] = useState("")
  const [vehicleError, setVehicleError] = useState("")
  const [make, setMake] = useState("")
  const [model, setModel] = useState("")
  const [registrationNumber, setRegistrationNumber] = useState("")

  const { customerId } = useParams()

    useEffect(() => {
    const getCustomerDetails = async () => {
      setCustomer(null)
      setCustomerError("")

      const id = Number(customerId)

      if (!Number.isInteger(id) || id <= 0) {
        setCustomerError("Invalid customer ID.")
        return
      }

      const token = localStorage.getItem("token")

      if (!token) {
        setCustomerError("You must be logged in to view customer details.")
        return
      }

      try
      {
        const response = await fetch(`/api/customers/${id}`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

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
        setCustomerError("Unable to connect to server.")
      }
    }

    getCustomerDetails()
  }, [customerId])

  const handleSubmit = async (event: React.SubmitEvent<HTMLFormElement>) => {
    event.preventDefault()

    setVehicleError("")
    setCustomerError("")

    const vehicle = {
      make: make.trim(),
      model: model.trim(),
      registrationNumber: registrationNumber.trim()
    }

    const id = Number(customerId)

    if (!Number.isInteger(id) || id <= 0) {
      setCustomerError("Invalid customer ID.")
      return
    }

    const token = localStorage.getItem("token")

    if (!token) {
      setCustomerError("You must be logged in to add a vehicle.")
      return
    }

    try 
    {
      const response = await fetch(`/api/vehicles/${id}/vehicles`, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify(vehicle)
      })

      if(!response.ok)
      {
        setVehicleError("Unable to add vehicle.")
        return
      }

      const newVehicle = await response.json()

      setCustomer(previous => {
        if (!previous) return previous

        return {
          ...previous,
          vehicles: [...previous.vehicles, newVehicle]
        }
      })

      setMake("")
      setModel("")
      setRegistrationNumber("")
    }
    catch
    {
      setVehicleError("Unable to connect to server.")
    }
  }
  return (
    <div className="add-vehicle-page">
      <div className="add-vehicle-header">
        <h1>Add Vehicle</h1>
      </div>

      {customerError && <p>{customerError}</p>}
      {vehicleError && <p>{vehicleError}</p>}

      {customer && (
        <div className="add-vehicle-customer">
          <span>Customer</span>
          <p>{customer.firstName} {customer.lastName}</p>
        </div>
      )}

      {customer && (
        <form className="add-vehicle-form" onSubmit={handleSubmit}>
          <label>Make</label>
          <input
            required
            type="text"
            placeholder="Make"
            value={make}
            onChange={(e) => setMake(e.target.value)}
          />

          <label>Model</label>
          <input
            required
            type="text"
            placeholder="Model"
            value={model}
            onChange={(e) => setModel(e.target.value)}
          />

          <label>Registration Number</label>
          <input
            type="text"
            placeholder="Registration Number"
            value={registrationNumber}
            onChange={(e) => setRegistrationNumber(e.target.value)}
          />

          <button type="submit">Add Vehicle</button>
        </form>
      )}
    </div>
  )
}

export default AddVehicle