import { FontAwesomeIcon } from '@fortawesome/react-fontawesome'
import {
  faInbox, faBox, faPlus, faXmark, faCircleCheck, faPiggyBank, faWallet,
  faArrowTrendDown, faBullseye, faHouse, faKey, faReceipt, faUsers,
  faRightLeft, faNoteSticky, faArrowTrendUp, faWandMagicSparkles, faCopy,
  faCheck, faPencil, faTrash, faClockRotateLeft, faCalendar, faRightToBracket,
  faCrown, faUser, faShieldHalved, faUserMinus, faBoxesStacked, faEnvelope,
  faLock, faFileLines, faChartPie, faBolt, faArrowRight, faScaleBalanced,
  faGauge, faRightFromBracket,
} from '@fortawesome/free-solid-svg-icons'

// Thin wrapper so Font Awesome icons accept the same props the app used with
// lucide-react (size as a pixel number, color, className, style).
const make = (icon) => function Icon({ size, color, className, style, ...rest }) {
  return (
    <FontAwesomeIcon
      icon={icon}
      className={className}
      style={{
        fontSize: size ? `${size}px` : undefined,
        color,
        ...style,
      }}
      {...rest}
    />
  )
}

export const Inbox = make(faInbox)
export const Package = make(faBox)
export const Plus = make(faPlus)
export const X = make(faXmark)
export const CheckCircle2 = make(faCircleCheck)
export const PiggyBank = make(faPiggyBank)
export const Wallet = make(faWallet)
export const TrendingDown = make(faArrowTrendDown)
export const Target = make(faBullseye)
export const Home = make(faHouse)
export const KeyRound = make(faKey)
export const Receipt = make(faReceipt)
export const Users = make(faUsers)
export const ArrowLeftRight = make(faRightLeft)
export const StickyNote = make(faNoteSticky)
export const TrendingUp = make(faArrowTrendUp)
export const Sparkles = make(faWandMagicSparkles)
export const Copy = make(faCopy)
export const Check = make(faCheck)
export const Pencil = make(faPencil)
export const Trash2 = make(faTrash)
export const History = make(faClockRotateLeft)
export const Calendar = make(faCalendar)
export const LogIn = make(faRightToBracket)
export const Crown = make(faCrown)
export const User = make(faUser)
export const ShieldPlus = make(faShieldHalved)
export const ShieldCheck = make(faShieldHalved)
export const UserMinus = make(faUserMinus)
export const Boxes = make(faBoxesStacked)
export const Mail = make(faEnvelope)
export const Lock = make(faLock)
export const FileText = make(faFileLines)
export const PieChart = make(faChartPie)
export const Zap = make(faBolt)
export const ArrowRight = make(faArrowRight)
export const Scale = make(faScaleBalanced)
export const LayoutDashboard = make(faGauge)
export const LogOut = make(faRightFromBracket)
