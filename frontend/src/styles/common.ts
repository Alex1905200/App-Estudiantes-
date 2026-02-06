import {
  colors,
  spacing,
  borderRadius,
  fontSize,
  fontWeight,
  shadows,
} from "./variables";

export const buttonStyles = {
  base: {
    padding: `${spacing.md} ${spacing.xl}`,
    borderRadius: borderRadius.md,
    border: "none",
    fontSize: fontSize.base,
    fontWeight: fontWeight.medium,
    cursor: "pointer",
    transition: "all 0.2s",
    display: "inline-block",
    textDecoration: "none",
    textAlign: "center" as const,
  },
  primary: {
    backgroundColor: colors.primaryLight,
    color: colors.white,
  },
  secondary: {
    backgroundColor: colors.gray500,
    color: colors.white,
  },
  success: {
    backgroundColor: colors.success,
    color: colors.white,
  },
  danger: {
    backgroundColor: colors.error,
    color: colors.white,
  },
  disabled: {
    opacity: 0.6,
    cursor: "not-allowed",
  },
};

export const cardStyles = {
  base: {
    backgroundColor: colors.white,
    borderRadius: borderRadius.lg,
    padding: spacing.xl,
    boxShadow: shadows.md,
  },
  bordered: {
    border: `1px solid ${colors.gray200}`,
  },
};

export const tableStyles = {
  container: {
    backgroundColor: colors.white,
    borderRadius: borderRadius.lg,
    boxShadow: shadows.md,
    overflow: "auto" as const,
  },
  table: {
    width: "100%",
    borderCollapse: "collapse" as const,
  },
  th: {
    padding: spacing.md,
    textAlign: "left" as const,
    fontWeight: fontWeight.semibold,
    color: colors.gray700,
    borderBottom: `2px solid ${colors.gray200}`,
    fontSize: fontSize.sm,
    backgroundColor: colors.gray100,
  },
  td: {
    padding: spacing.md,
    color: colors.gray600,
    fontSize: fontSize.sm,
    borderBottom: `1px solid ${colors.gray200}`,
  },
  row: {
    transition: "background-color 0.2s",
  },
};

export const badgeStyles = {
  base: {
    padding: `${spacing.xs} ${spacing.md}`,
    borderRadius: borderRadius.full,
    fontSize: fontSize.sm,
    fontWeight: fontWeight.medium,
    display: "inline-block",
  },
  success: {
    backgroundColor: colors.successLight,
    color: colors.successDark,
  },
  error: {
    backgroundColor: colors.errorLight,
    color: colors.errorDark,
  },
  warning: {
    backgroundColor: colors.warningLight,
    color: colors.warningDark,
  },
  info: {
    backgroundColor: colors.infoLight,
    color: colors.infoDark,
  },
};

export const containerStyles = {
  page: {
    maxWidth: "1400px",
    margin: "0 auto",
    padding: `${spacing["2xl"]} ${spacing.md}`,
  },
  narrow: {
    maxWidth: "1200px",
    margin: "0 auto",
    padding: `${spacing["2xl"]} ${spacing.md}`,
  },
};

export const gridStyles = {
  base: {
    display: "grid",
    gap: spacing.xl,
  },
  cols2: {
    gridTemplateColumns: "repeat(2, 1fr)",
  },
  cols3: {
    gridTemplateColumns: "repeat(3, 1fr)",
  },
  cols4: {
    gridTemplateColumns: "repeat(4, 1fr)",
  },
  responsive: {
    gridTemplateColumns: "repeat(auto-fit, minmax(250px, 1fr))",
  },
};

export const textStyles = {
  title: {
    fontSize: fontSize["3xl"],
    fontWeight: fontWeight.bold,
    color: colors.gray900,
    marginBottom: spacing.xl,
  },
  subtitle: {
    fontSize: fontSize["2xl"],
    fontWeight: fontWeight.semibold,
    color: colors.gray800,
    marginTop: spacing.xl,
    marginBottom: spacing.md,
  },
  heading: {
    fontSize: fontSize.xl,
    fontWeight: fontWeight.semibold,
    color: colors.gray800,
    marginBottom: spacing.md,
  },
  body: {
    fontSize: fontSize.base,
    color: colors.gray600,
    lineHeight: 1.6,
  },
};
