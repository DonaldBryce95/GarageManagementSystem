import { useEffect, useState } from "react"
import { useParams } from "react-router-dom"
import './VehicleBookings.css'


type Booking = {
  bookingId: number
  mechanicId: number
  vehicleId: number
  bookingStatus: BookingStatus
  bookingType: BookingType
  appointmentDate: string
  duration: string
  endDateTime: string 
}

const BookingStatus = {
  Pending: 0,
  Confirmed:  1,
  AwaitingRepair: 2,
  Completed: 3
} as const

type BookingStatus = typeof BookingStatus[keyof typeof BookingStatus]

const BookingType = {
  Service: 0,
  Repair: 1
} as const

const bookingStatusNames = [
  "Pending",
  "Confirmed",
  "Awaiting Repair",
  "Completed"
]

const bookingTypeNames = [
  "Service",
  "Repair"
]

type BookingType = typeof BookingType[keyof typeof BookingType]

function VehicleBookings() {

  const [bookings, setBookings] = useState<Booking[]>([])
  const [bookingError, setBookingError] = useState("")

  const { vehicleId } = useParams()

  useEffect(() => {
    const token = localStorage.getItem("token")

    if (!token) {
      setBookingError("You must be logged in to view booking details.")
      return
    }
    const getBookings = async () => {

      setBookingError("")

      const id = Number(vehicleId)

      if (!Number.isInteger(id) || id <= 0) {
        setBookingError("Invalid vehicle ID.")
        return
      }
      try
      {
        const response = await fetch(`/api/bookings/${id}/bookings`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
        )

        if(!response.ok)
        {
          setBookingError("Unable to get vehicle booking.")
          return
        }

        const data = await response.json()

        setBookings(data)
      }
      catch
      {
        setBookingError("Unable to connect to server.")
      }
    }

    getBookings()
  }, [vehicleId])
  return (
    <div className="vehicle-booking-page">
      {bookingError && <p>{bookingError}</p>}

      <div className="vehicle-booking-header">
        <h1>Vehicle Bookings</h1>
      </div>
      
      {bookings.length === 0 && !bookingError ? (
        <p className="vehicle-booking-empty">No bookings found.</p>
      ) : (
      <div className="vehicle-booking-list">
        {bookings.map(booking => (
          <div className="vehicle-booking-card" key={booking.bookingId}>
            <div className="vehicle-booking-info">
              <h3>{bookingTypeNames[booking.bookingType]}</h3>

              <p>
                <strong>Mechanic ID:</strong> {booking.mechanicId}
              </p>

              <p>
                <strong>Vehicle ID:</strong> {booking.vehicleId}
              </p>

              <p>
                <strong>Date:</strong>{" "}
                {new Date(booking.appointmentDate).toLocaleDateString()}
              </p>

              <p>
                <strong>Time:</strong>{" "}
                {new Date(booking.appointmentDate).toLocaleTimeString([], {
                  hour: "2-digit",
                  minute: "2-digit"
                })}
                {" - "}
                {new Date(booking.endDateTime).toLocaleTimeString([], {
                  hour: "2-digit",
                  minute: "2-digit"
                })}
              </p>

              <p>
                <strong>Duration:</strong> {booking.duration}
              </p>
            </div>

            <span className={`vehicle-booking-status status-${booking.bookingStatus}`}>
              {bookingStatusNames[booking.bookingStatus]}
            </span>
          </div>
        ))}
        </div>
      )}
    </div>
  )
}

export default VehicleBookings