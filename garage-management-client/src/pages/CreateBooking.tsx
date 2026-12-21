import { useEffect, useState, type SubmitEvent } from "react"
import './CreateBooking.css'

type Customer = {
  customerId: number
  firstName: string
  lastName: string
  vehicles: Vehicle[]
}

type Vehicle = {
  vehicleId: number
  make: string
  model: string
  registrationNumber: string
}

type Mechanic = {
  mechanicId: number
  firstName: string
  lastName: string
}

function CreateBooking() {
  const [customers, setCustomers] = useState<Customer[]>([])
  const [customerError, setCustomerError] = useState("")
  const [selectedCustomerId, setSelectedCustomerId] = useState("")
  const [vehicles, setVehicles] = useState<Vehicle[]>([])
  const [selectedVehicleId, setSelectedVehicleId] = useState("")
  const [appointmentDate, setAppointmentDate] = useState("")
  const [startTime, setStartTime] = useState("")
  const [mechanics, setMechanics] = useState<Mechanic[]>([])
  const [selectedMechanicId, setSelectedMechanicId] = useState("")
  const [bookingType, setBookingType] = useState("")
  const [bookingError, setBookingError] = useState("")
  const [bookingSuccess, setBookingSuccess] = useState("")

  useEffect(() => {
    const getCustomers = async () => {
      setCustomerError("")
      try
      {
        const response = await fetch(`http://localhost:5022/api/customers`
        )

        if(!response.ok)
        {
          setCustomerError("Unable to get customers.")
          return
        }

        const data = await response.json()

        setCustomers(data)
      }
      catch 
      {
        setCustomerError("Unable to connect to server.")
      }
    }

    getCustomers()
  }, [])

  useEffect(() => {
    if (!selectedCustomerId) {
      setVehicles([])
      setSelectedVehicleId("")
      return
    }

    const getCustomerVehicles = async () => {
      setSelectedVehicleId("")
      try 
      {
        const response = await fetch(
          `http://localhost:5022/api/customers/${selectedCustomerId}`
        )

        if (!response.ok) {
          setVehicles([])
          return
        }

        const data = await response.json()
        setVehicles(data.vehicles)
      }
      catch 
      {
        setVehicles([])
      }
    }

    getCustomerVehicles()

  }, [selectedCustomerId])

  useEffect(() => {
    const getMechanics = async () => {
      setSelectedMechanicId("")
      try 
      {
        const response = await fetch(`http://localhost:5022/api/mechanics`         
        )

        if(!response.ok)
        {
          setMechanics([])
          return
        }

        const data = await response.json()

        setMechanics(data)
      }
      catch
      {
        setMechanics([])
      }
    }

    getMechanics()
  }, [])

  const handleSubmit = async (e: SubmitEvent<HTMLFormElement>) => {
    e.preventDefault()

    setBookingError("")
    setBookingSuccess("")

    const appointmentDateTime = `${appointmentDate}T${startTime}:00`

    try 
    {
      const response = await fetch(`http://localhost:5022/api/bookings/${selectedCustomerId}/${selectedVehicleId}/${selectedMechanicId}/book`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json"
          },
          body: JSON.stringify({
            bookingType: Number(bookingType),
            appointmentDate: appointmentDateTime
          })
        }
      )

      if (!response.ok) {
        const errorData = await response.json()
        setBookingError(errorData.message || "Unable to create booking.")
        return
      }

      setBookingSuccess("Booking created successfully.")
    }
    catch
    {
      setBookingError("Unable to connect to server.")
    }
  }
  return (
    <div className="create-booking-page">
      {customerError && <p className="create-booking-error">{customerError}</p>}
      {bookingError && <p className="create-booking-error">{bookingError}</p>}
      {bookingSuccess && <p className="create-booking-success">{bookingSuccess}</p>}

      <h1>Create Booking</h1>

      <form className="create-booking-form" onSubmit={handleSubmit}>
        <label htmlFor="customer">Customer</label>

        <select
          id="customer"
          value={selectedCustomerId}
          onChange={e => setSelectedCustomerId(e.target.value)}
          required
        >
          <option value="">Select a customer</option>

          {customers.map(customer => (
            <option key={customer.customerId} value={customer.customerId}>
              {customer.firstName} {customer.lastName}
            </option>
          ))}
        </select>

        <label htmlFor="vehicle">Vehicle</label>

        <select
          id="vehicle"
          value={selectedVehicleId}
          onChange={e => setSelectedVehicleId(e.target.value)}
          disabled={!selectedCustomerId}
          required
        >
          <option value="">Select a vehicle</option>

          {vehicles.map(vehicle => (
            <option key={vehicle.vehicleId} value={vehicle.vehicleId}>
              {vehicle.make} {vehicle.model} - {vehicle.registrationNumber}
            </option>
          ))}
        </select>

        <label htmlFor="appointmentDate">Appointment Date</label>

        <input
          type="date"
          id="appointmentDate"
          value={appointmentDate}
          onChange={e => setAppointmentDate(e.target.value)}
          required
        />

        <label htmlFor="startTime">Start Time</label>

        <input
          type="time"
          id="startTime"
          value={startTime}
          onChange={e => setStartTime(e.target.value)}
          required
        />

        <label htmlFor="mechanic">Mechanic</label>

        <select
          id="mechanic"
          value={selectedMechanicId}
          onChange={e => setSelectedMechanicId(e.target.value)}
          disabled={mechanics.length === 0}
          required
        >
          <option value="">Select a mechanic</option>

          {mechanics.map(mechanic => (
            <option key={mechanic.mechanicId} value={mechanic.mechanicId}>
              {mechanic.firstName} {mechanic.lastName}
            </option>
          ))}
        </select>

        <label htmlFor="bookingType">Booking Type</label>

        <select
          id="bookingType"
          value={bookingType}
          onChange={e => setBookingType(e.target.value)}
          required
        >
          <option value="">Select booking type</option>
          <option value="0">Service (1 hour)</option>
          <option value="1">Repair (2 hours)</option>
        </select>
      
        <button type="submit">Create Booking</button>
      </form>
    </div>
  )
}

export default CreateBooking