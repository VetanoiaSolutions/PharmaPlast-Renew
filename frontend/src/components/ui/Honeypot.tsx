/** Hidden field people never see or fill. Bots fill every input; the API then drops the submission. */
export function Honeypot({ value, onChange }: { value: string; onChange: (v: string) => void }) {
  return (
    <div aria-hidden="true" className="absolute -start-[9999px] h-0 w-0 overflow-hidden">
      <label>Website<input type="text" tabIndex={-1} autoComplete="off" value={value} onChange={e => onChange(e.target.value)} /></label>
    </div>
  )
}
