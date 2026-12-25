import { useEffect, useState } from "react"
import { useParams } from "react-router-dom"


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
    const getBookings = async () => {

      setBookingError("")

      const token = localStorage.getItem("token")

      const id = Number(vehicleId)

      if (!Number.isInteger(id) || id <= 0) {
        setBookingError("Invalid vehicle ID.")
        return
      }
      try
      {
        const response = await fetch(`http://localhost:5022/api/bookings/${id}/bookings`, {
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

      {bookings.length === 0 && (
        <p>No bookings found.</p>
      )}

      <h1>Vehicle Bookings</h1>

      {bookings.map(booking => (
        <div key={booking.bookingId}>
          <p>{booking.mechanicId}</p>
          <p>{booking.vehicleId}</p>
          <p>{bookingStatusNames[booking.bookingStatus]}</p>
          <p>{bookingTypeNames[booking.bookingType]}</p>
          <p>{booking.appointmentDate}</p>
          <p>{booking.duration}</p>
          <p>{booking.endDateTime}</p>
        </div>
      ))}
    </div>
  )
}

export default VehicleBookings