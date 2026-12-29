import { useEffect, useState } from "react"
import { useNavigate } from "react-router-dom"
import "./Bookings.css"

type Booking = {
  bookingId: number
  mechanicId: number
  firstName: string
  lastName: string
  appointmentDate: string
  endDateTime: string
  bookingType: BookingType
  bookingStatus: BookingStatus
}

const BookingStatus = {
  Pending: 0,
  Confirmed: 1,
  AwaitingRepair: 2,
  Completed: 3
} as const

type BookingStatus = typeof BookingStatus[keyof typeof BookingStatus]

const BookingType = {
  Service: 0,
  Repair: 1
} as const

type BookingType = typeof BookingType[keyof typeof BookingType]

type Mechanic = {
  mechanicId: number
  firstName: string
  lastName: string
}

const weekdays = [
  "Monday",
  "Tuesday",
  "Wednesday",
  "Thursday",
  "Friday"
]

const workingHours = {
  start: 8,
  end: 17
}

const hours = Array.from(
  { length: workingHours.end - workingHours.start },
  (_, index) => workingHours.start + index
)

function getDateKey(date: Date) {
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, "0")
  const day = String(date.getDate()).padStart(2, "0")

  return `${year}-${month}-${day}`
}

function Bookings() {
  const [bookings, setBookings] = useState<Booking[]>([])
  const [bookingError, setBookingError] = useState("")
  const [mechanics, setMechanics] = useState<Mechanic[]>([])
  const [mechanicError, setMechanicError] = useState("")

  const navigate = useNavigate()

  const [startDate, setStartDate] = useState(() => {
    const date = new Date()
    const day = date.getDay()

    date.setDate(date.getDate() + (day === 0 ? 1 : 1 - day))
    date.setHours(0, 0, 0, 0)

    return date
  })

  useEffect(() => {
    const getBookings = async () => {
      setBookingError("")

      const token = localStorage.getItem("token")

      if (!token) {
        setBookingError("You must be logged in to view bookings.")
        return
      }

      try {
        const formattedDate = getDateKey(startDate)

        const response = await fetch(
          `/api/bookings/weekly?startDate=${formattedDate}`, {
            headers: {
              Authorization: `Bearer ${token}`
            }
          }
        )

        if (!response.ok) {
          setBookingError("Unable to get bookings.")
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
  }, [startDate])

  useEffect(() => {
    const getMechanics = async () => {
      setMechanicError("")

      const token = localStorage.getItem("token")

      if (!token) {
        setMechanicError("You must be logged in to get mechanics.")
        return
      }

      try {
        const response = await fetch(`/api/mechanics?page=1&pageSize=9`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

        if (!response.ok) {
          setMechanicError("Unable to get mechanics.")
          return
        }

        const data = await response.json()
        setMechanics(data.items)
      } 
      catch 
      {
        setMechanicError("Unable to connect to server.")
      }
    }

    getMechanics()
  }, [])

  const previousWeek = () => {
    const date = new Date(startDate)
    date.setDate(date.getDate() - 7)
    setStartDate(date)
  }

  const nextWeek = () => {
    const date = new Date(startDate)
    date.setDate(date.getDate() + 7)
    setStartDate(date)
  }

  const weekDates = weekdays.map((_, index) => {
    const date = new Date(startDate)
    date.setDate(date.getDate() + index)
    return date
  })

  const weekRange = `${weekDates[0].toLocaleDateString("en-GB", {
    day: "numeric",
    month: "short"
  })} – ${weekDates[4].toLocaleDateString("en-GB", {
    day: "numeric",
    month: "short",
    year: "numeric"
  })}`

  const getBookingsForDay = (mechanicId: number, date: Date) => {
    const dateKey = getDateKey(date)

    return bookings.filter(booking => {
      const appointmentDate = new Date(booking.appointmentDate)

      return (
        booking.mechanicId === mechanicId &&
        getDateKey(appointmentDate) === dateKey
      )
    })
  }

  const getBookingPosition = (booking: Booking) => {
    const start = new Date(booking.appointmentDate)
    const end = new Date(booking.endDateTime)

    const startMinutes =
      (start.getHours() - workingHours.start) * 60 + start.getMinutes()

    const durationMinutes =
      (end.getTime() - start.getTime()) / 60000

    const totalMinutes =
      (workingHours.end - workingHours.start) * 60

    return {
      left: `${(startMinutes / totalMinutes) * 100}%`,
      width: `${(durationMinutes / totalMinutes) * 100}%`
    }
  }

  const getBookingTypeName = (bookingType: BookingType) => {
    return bookingType === BookingType.Service ? "Service" : "Repair"
  }

  const getBookingStatusName = (bookingStatus: BookingStatus) => {
    const statuses = [
      "Pending",
      "Confirmed",
      "Awaiting Repair",
      "Completed"
    ]

    return statuses[bookingStatus] ?? "Unknown"
  }

  return (
    <div className="bookings-page">
      <div className="bookings-heading">
        <div>
          <h1>Bookings</h1>
          <p>Weekly mechanic schedule</p>
        </div>

        <div className="week-navigation">
          <button onClick={previousWeek}>Previous Week</button>
          <span>{weekRange}</span>
          <button onClick={nextWeek}>Next Week</button>
        </div>
      </div>

      <div className="booking-legend">
        <div>
          <span className="legend-colour service-colour"></span>
          Service
        </div>

        <div>
          <span className="legend-colour repair-colour"></span>
          Repair
        </div>

        <button 
        className="create-booking-button-p1"
        onClick={() => navigate(`/bookings/create`)}
        >
          Create Booking
        </button>
      </div>

      {bookingError && <p className="booking-error">{bookingError}</p>}
      {mechanicError && <p className="booking-error">{mechanicError}</p>}

      <div className="timetable-container">
        <div className="timetable">
          <div className="timetable-header">
            <div className="mechanic-header">Mechanic</div>

            {weekdays.map((weekday, index) => (
              <div className="day-header" key={weekday}>
                <strong>{weekday}</strong>

                <span>
                  {weekDates[index].toLocaleDateString("en-GB", {
                    day: "numeric",
                    month: "short"
                  })}
                </span>

                <div className="day-hours">
                  {hours.filter(hour => hour % 2 === 0).map(hour => (
                    <span
                      key={hour}
                      style={{
                        gridColumn: hour - workingHours.start + 1
                      }}
                    >
                      {String(hour).padStart(2, "0")}:00
                    </span>
                  ))}
                </div>
              </div>
            ))}
          </div>

          <div className="timetable-body">
            {mechanics.map(mechanic => (
              <div className="mechanic-row" key={mechanic.mechanicId}>
                <div className="mechanic-name">
                  <strong>
                    {mechanic.firstName} {mechanic.lastName}
                  </strong>
                </div>

                {weekDates.map((date, index) => {
                  const dayBookings = getBookingsForDay(
                    mechanic.mechanicId,
                    date
                  )

                  return (
                    <div className="day-cell" key={index}>
                      <div className="time-grid">
                        {hours.map(hour => (
                          <div className="time-grid-line" key={hour} />
                        ))}
                      </div>

                      <div className="booking-area">
                        {dayBookings.map(booking => (
                          <div
                            key={booking.bookingId}
                            className={`booking-bar ${
                              booking.bookingType === BookingType.Service
                                ? "service-booking"
                                : "repair-booking"
                            }`}
                            style={getBookingPosition(booking)}
                            title={`${getBookingTypeName(booking.bookingType)} - ${booking.firstName} ${booking.lastName} - ${getBookingStatusName(booking.bookingStatus)}`}
                          />
                        ))}
                      </div>
                    </div>
                  )
                })}
              </div>
            ))}

            {mechanics.length === 0 && !mechanicError && (
              <p className="no-mechanics">No mechanics found.</p>
            )}
          </div>
        </div>
      </div>
    </div>
  )
}

export default Bookings