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

type ServiceKit = {
  serviceKitId: number
  make: string
  model: string
  serviceKitParts: ServiceKitPart[]
}

type ServiceKitPart = {
  serviceKitPartId: number
  serviceKitId: number
  partId: number
  quantity: number
  productName: string
  productNumber : string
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

  const [serviceKit, setServiceKit] = useState<ServiceKit | null>(null)
  const [serviceKitError, setServiceKitError] = useState("")

  const canGetServiceKit =
  selectedCustomerId !== "" && 
  selectedVehicleId !== "" && 
  selectedMechanicId !== "" && 
  appointmentDate !== "" && 
  startTime !== "" && 
  bookingType === "0"

  const canSubmit =
  selectedCustomerId !== "" &&
  selectedVehicleId !== "" &&
  selectedMechanicId !== "" &&
  appointmentDate !== "" &&
  startTime !== "" &&
  (
    bookingType === "1" ||
    (bookingType === "0" && serviceKit !== null)
  )

  useEffect(() => {
    const getCustomers = async () => {
      setCustomerError("")

      const token = localStorage.getItem("token")
      
      if (!token) {
        setCustomerError("You must be logged in to get customers.")
        return
      }

      try
      {
        const response = await fetch(`/api/customers`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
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
      setServiceKit(null)
      setServiceKitError("")
      return
    }

    const getCustomerVehicles = async () => {
      setSelectedVehicleId("")
      setServiceKit(null)
      setServiceKitError("")

      const token = localStorage.getItem("token")

      if (!token) {
        setCustomerError("You must be logged in to get customer vehicles.")
        return
      }

      try 
      {
        const response = await fetch(
          `/api/customers/${selectedCustomerId}`, {
            headers: {
              Authorization: `Bearer ${token}`
            }
          }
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

      const token = localStorage.getItem("token")

      if (!token) {
        setCustomerError("You must be logged in to get mechanics.")
        return
      }
      try 
      {
        const response = await fetch(`/api/mechanics`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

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
    setServiceKitError("")

    const token = localStorage.getItem("token")

    if (!token) {
      setCustomerError("You must be logged in to submit form.")
      return
    }

    const appointmentDateTime = `${appointmentDate}T${startTime}:00`

    try 
    {
      const response = await fetch(`/api/bookings/${selectedCustomerId}/${selectedVehicleId}/${selectedMechanicId}/book`,
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`
          },
          body: JSON.stringify({
            bookingType: Number(bookingType),
            appointmentDate: appointmentDateTime,
            serviceKitId: serviceKit?.serviceKitId
          })
        }
      )

      if (!response.ok) {
        const errorData = await response.json()
        setBookingError(errorData.message || "Unable to create booking.")
        return
      }

      setBookingSuccess("Booking created successfully.")

      setServiceKit(null)
    }
    catch
    {
      setBookingError("Unable to connect to server.")
    }
  }

  const handleSearchKit = async () => {

    setServiceKitError("")

    const token = localStorage.getItem("token")

    if (!token) {
      setCustomerError("You must be logged in to get service kits.")
      return
    }

    const selectedVehicle = vehicles.find(
      vehicle => vehicle.vehicleId === Number(selectedVehicleId)
    )

    if (!selectedVehicle) {
      setServiceKitError("Unable to find selected vehicle.")
      return
    }

    try 
    {
      const response = await fetch(`/api/parts/service-kit/${selectedVehicle.make}/${selectedVehicle.model}`, {
        headers: {
          Authorization: `Bearer ${token}`
        }
      })

      if(!response.ok)
      {
        setServiceKitError("Unable to get service kit.")
        return
      }

      const data: ServiceKit = await response.json()

      setServiceKit(data)

      setServiceKitError("")
    }
    catch 
    {
      setServiceKitError("Unable to connect to server.")
    }
  }
  return (
    <div className="create-booking-page">
      {customerError && <p className="create-booking-error">{customerError}</p>}
      {bookingError && <p className="create-booking-error">{bookingError}</p>}
      {bookingSuccess && <p className="create-booking-success">{bookingSuccess}</p>}

      {serviceKitError && <p>{serviceKitError}</p>}

      <h1>Create Booking</h1>

      <form id="booking-form" className="create-booking-form" onSubmit={handleSubmit}>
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
          onChange={e => { 
            setSelectedVehicleId(e.target.value)
            setServiceKit(null)
            setServiceKitError("")
          }}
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
          onChange={e => { 
            setBookingType(e.target.value)
            setServiceKit(null)
            setServiceKitError("")
          }}
          required
        >
          <option value="">Select booking type</option>
          <option value="0">Service (1 hour)</option>
          <option value="1">Repair (2 hours)</option>
        </select>

        {canGetServiceKit && (
          <button
          type="button"
          className="get-service-kit-button"
          onClick={handleSearchKit}
          >
            Get Service Kit
          </button>
        )}
      </form>
      
      {serviceKit && (
        <div className="service-kit">
          <div className="service-kit-card">
            <h2>{serviceKit.make} {serviceKit.model} Service Kit</h2>

            {serviceKit.serviceKitParts.map(part => (
              <div className="service-kit-part" key={part.serviceKitPartId}>
                <div>
                  <p className="service-kit-part-name">{part.productName}</p>
                  <p className="service-kit-part-number">
                    Product Number: {part.productNumber}
                  </p>
                </div>

                <p className="service-kit-part-quantity">
                  Qty: {part.quantity}
                </p>
              </div>
            ))}
          </div>
        </div>
      )}
      {canSubmit && (
        <button
        form="booking-form"
        type="submit"
        className="create-booking-button"
        >
          Create Booking
        </button>
      )}
    </div>
  )
}

export default CreateBooking