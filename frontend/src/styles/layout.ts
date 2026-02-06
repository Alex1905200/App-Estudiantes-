import { colors, spacing, shadows } from "./variables";

export const navbarStyles = {
  nav: {
    backgroundColor: colors.primary,
    padding: `${spacing.md} 0`,
    boxShadow: shadows.md,
  },
  container: {
    maxWidth: "1400px",
    margin: "0 auto",
    padding: `0 ${spacing.md}`,
    display: "flex",
    justifyContent: "space-between",
    alignItems: "center",
  },
  brand: {
    color: colors.white,
    fontSize: "1.5rem",
    fontWeight: 700,
    textDecoration: "none",
  },
  links: {
    display: "flex",
    gap: spacing.xl,
  },
  link: {
    color: colors.white,
    textDecoration: "none",
    fontSize: "1rem",
    transition: "opacity 0.2s",
  },
  linkHover: {
    opacity: 0.8,
  },
};

export const appStyles = {
  app: {
    minHeight: "100vh",
    backgroundColor: colors.gray50,
  },
  main: {
    minHeight: "calc(100vh - 64px)",
  },
};
