import {cloneElement,useEffect,useId,useRef} from 'react'
import {ArrowRight,CalendarDays,Check,ChevronLeft,ChevronRight,CircleAlert,Inbox,Search,X} from 'lucide-react'
import {Link} from 'react-router-dom'
export function Brand() {return <span className="brand"><span className="brand-mark"><CalendarDays size={23} strokeWidth={1.8}/></span>EventSphere</span>}
export function Heading({title,description,action}){return <header className="page-heading"><div><h1>{title}</h1>{description && <p>{description}</p>}</div>{action}</header>}
export function Panel({title,action,children,className=''}){return <section className={'panel '+className}>{title && <header className="panel-head"><h2>{title}</h2>{action}</header>}{children}</section>}
export function ErrorBox({error,retry}){return error?<div className="error-box" role="alert"><CircleAlert size={17}/><span>{error.message || error}</span>{retry && <button className="text-button" onClick={retry}>Retry</button>}</div>:null}
export function Empty({title='No results',children}){return <div className="empty"><Inbox size={27}/><strong>{title}</strong>{children && <p>{children}</p>}</div>}
export function DataState({resource,children}){if(resource.error)return <ErrorBox error={resource.error} retry={resource.reload}/>;if(resource.data===undefined)return <div className="skeleton" role="status" aria-label="Loading"><i/><i/><i/></div>;return children(resource.data)}
export function Badge({value}){return <span className={'badge-status badge-'+String(value).toLowerCase().replace(/\s/g,'-')}><i/>{value}</span>}
export function Field({label,children,hint}) {
  const id=useId()
  return <div className="form-field"><label htmlFor={id}>{label}</label>{cloneElement(children,{id,'aria-describedby':hint?id+'-hint':undefined})}{hint&&<small id={id+'-hint'}>{hint}</small>}</div>
}
export function SearchBox({value='',onChange,label='Search'}){return <label className="search-box"><Search size={16}/><input aria-label={label} placeholder={label} value={value} maxLength={160} onChange={e=>onChange(e.target.value)}/></label>}
export function Filter({label,value,onChange,options}){return <label className="compact-filter"><span>{label}</span><select aria-label={label} value={value||''} onChange={e=>onChange(e.target.value)}>{options.map(opt=>{const [v,t]=Array.isArray(opt)?opt:[opt,opt];return <option key={v} value={v}>{t}</option>})}</select></label>}
export function Pagination({data,onPage}) {
  const pages=Math.max(1,Math.ceil(data.total/data.pageSize))
  return <div className="pagination-bar"><span>{data.total? (data.pageNumber-1)*data.pageSize+1:0}–{Math.min(data.pageNumber*data.pageSize,data.total)} of {data.total}</span><div>
    <button aria-label="Previous page" disabled={data.pageNumber<=1} onClick={()=>onPage(data.pageNumber-1)}><ChevronLeft size={16}/></button>
    <span>Page {data.pageNumber} of {pages}</span><button aria-label="Next page" disabled={data.pageNumber>=pages} onClick={()=>onPage(data.pageNumber+1)}><ChevronRight size={16}/></button></div></div>
}
export function Dialog({title,children,close}) {
  const ref=useRef(null), id=useId()
  useEffect(()=>{const dialog=ref.current;dialog.showModal();return ()=>dialog.close()},[])
  return <dialog ref={ref} aria-labelledby={id} onCancel={e=>{e.preventDefault();close()}} className="app-dialog"><div className="panel-head"><h2 id={id}>{title}</h2><button className="icon-btn" aria-label="Close dialog" onClick={close}><X size={18}/></button></div><div className="dialog-body">{children}</div></dialog>
}
export function Confirm({title,children,onConfirm,onClose,busy,error,danger=false,label='Confirm'}){return <Dialog title={title} close={()=>!busy&&onClose()}><p>{children}</p><ErrorBox error={error}/><div className="actions end"><button className="btn-lightline" disabled={busy} onClick={onClose}>Go back</button><button className={danger?'btn-dangerous':'btn-solid'} disabled={busy} onClick={onConfirm}>{busy?'Saving…':label}</button></div></Dialog>}
export function MoreLink({to,children}){return <Link className="more-link" to={to}>{children}<ArrowRight size={15}/></Link>}
