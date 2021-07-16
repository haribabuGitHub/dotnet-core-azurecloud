import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SupplementaldataComponent } from './supplementaldata.component';

describe('SupplementaldataComponent', () => {
  let component: SupplementaldataComponent;
  let fixture: ComponentFixture<SupplementaldataComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [SupplementaldataComponent]
    })
      .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SupplementaldataComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
