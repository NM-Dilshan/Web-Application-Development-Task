export const roundMoney = (value) => Number(Number(value || 0).toFixed(2))

export const calculateLine = (quantity, price, taxRate) => {
  const exclAmount = roundMoney(quantity * price)
  const taxAmount = roundMoney((exclAmount * taxRate) / 100)
  const inclAmount = roundMoney(exclAmount + taxAmount)

  return { exclAmount, taxAmount, inclAmount }
}
