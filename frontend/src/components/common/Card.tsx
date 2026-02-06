import { cardStyles } from "../../styles/common";

interface CardProps {
  children: React.ReactNode;
  title?: string;
  bordered?: boolean;
}

export default function Card({ children, title, bordered = false }: CardProps) {
  const style = bordered
    ? { ...cardStyles.base, ...cardStyles.bordered }
    : cardStyles.base;

  return (
    <div style={style}>
      {title && (
        <h3
          style={{ fontSize: "1.25rem", fontWeight: 600, marginBottom: "1rem" }}
        >
          {title}
        </h3>
      )}
      {children}
    </div>
  );
}
