import { buttonStyles } from "../../styles/common";

interface ButtonProps {
  children: React.ReactNode;
  onClick?: () => void;
  variant?: "primary" | "secondary" | "success" | "danger";
  disabled?: boolean;
  loading?: boolean;
  type?: "button" | "submit";
}

export default function Button({
  children,
  onClick,
  variant = "primary",
  disabled = false,
  loading = false,
  type = "button",
}: ButtonProps) {
  const variantStyle =
    buttonStyles[variant as keyof typeof buttonStyles] || buttonStyles.primary;

  const style = {
    ...buttonStyles.base,
    ...variantStyle,
    ...(disabled || loading ? buttonStyles.disabled : {}),
  };

  return (
    <button
      type={type}
      onClick={onClick}
      disabled={disabled || loading}
      style={style}
    >
      {loading ? "Cargando..." : children}
    </button>
  );
}
