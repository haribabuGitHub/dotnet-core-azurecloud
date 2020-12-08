import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CrudLookupComponent } from './lookup.component';

describe('CrudLookupComponent', () => {
  let component: CrudLookupComponent;
  let fixture: ComponentFixture<CrudLookupComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CrudLookupComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CrudLookupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
