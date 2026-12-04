import {Empty} from '../common/UI'
export default function Table({columns,rows,empty='No results',rowKey=(r,i)=>r.id||i}) {
  if(!rows.length)return <Empty title={empty}/>
  return <div className="table-wrap" tabIndex={0} aria-label="Scrollable data table"><table className="data-table"><thead><tr>{columns.map(([label])=><th scope="col" key={label}>{label}</th>)}</tr></thead>
    <tbody>{rows.map((row,i)=><tr key={rowKey(row,i)}>{columns.map(([label,render])=><td key={label}>{render(row)}</td>)}</tr>)}</tbody></table></div>
}
